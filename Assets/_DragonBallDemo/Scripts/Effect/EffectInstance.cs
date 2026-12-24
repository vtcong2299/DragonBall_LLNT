using System.Collections.Generic;
using UnityEngine;

namespace DragonBallDemo
{
    public interface IEffectResources
    {
        Texture GetTexture(string name);
        float TextureScale(Texture tex);
        SpineAsset GetSpine(string id);
    }

    public class EffectInstance
    {
        struct Particle
        {
            public Vector2 Pos, Vel;
            public float Age, Life, Rot, Spin;
        }

        class Emitter
        {
            public int Node;
            public EffectParticleDef Def;
            public float Acc;
            public bool Burst;
            public readonly List<Particle> Items = new();
        }

        static readonly List<Vector3> SpineVerts = new();
        static readonly List<Vector2> SpineUvs = new();
        static readonly List<Color32> SpineColors = new();
        static readonly List<int> SpineTris = new();

        public readonly EffectDef Def;
        public float Start;
        public Vector2 From, To;
        public float MoveTime;
        public float MaxLife = -1f;
        public bool Loop;
        public bool Flip;

        readonly Affine2D[] _world;
        readonly Color[] _color;
        readonly byte[] _state;
        readonly float[] _u;
        readonly List<Emitter> _emitters = new();
        readonly List<Vector3>[] _trails;
        readonly SpineSkeleton[] _spines;
        readonly Texture[] _spineTex;
        readonly int _seed;
        System.Random _rng;
        float _last = -1f;
        Affine2D _root;

        public float LocalTime => _last;

        // tạo trạng thái chạy cho một định nghĩa hiệu ứng
        public EffectInstance(EffectDef def, int seed)
        {
            Def = def;
            int n = def.nodes.Length;
            _world = new Affine2D[n];
            _color = new Color[n];
            _state = new byte[n];
            _u = new float[n];
            _trails = new List<Vector3>[n];
            _spines = new SpineSkeleton[n];
            _spineTex = new Texture[n];
            _seed = seed;
            for (int i = 0; i < n; i++)
            {
                EffectParticleDef[] ps = def.nodes[i].particles;
                if (ps == null) continue;
                foreach (EffectParticleDef p in ps) _emitters.Add(new Emitter { Node = i, Def = p });
            }
            Reset();
        }

        // đưa hạt, vệt và bộ sinh số ngẫu nhiên về đầu
        void Reset()
        {
            _rng = new System.Random(_seed);
            foreach (Emitter e in _emitters)
            {
                e.Items.Clear();
                e.Acc = 0;
                e.Burst = false;
            }
            foreach (List<Vector3> t in _trails) t?.Clear();
        }

        // tính một frame và đẩy hình vào builder; trả false khi đã chạy xong
        public bool Update(float now, EffectMeshBuilder builder, IEffectResources res)
        {
            float t = now - Start;
            if (t < 0) return true;
            float life = Def.life > 0 ? Def.life : 1f;
            if (MaxLife > 0 && t > MaxLife) return false;
            if (Loop) t %= life;
            else if (t > life) return false;
            if (t < _last) Reset();
            float step = _last < 0 || t < _last ? 0f : t - _last;
            _last = t;
            Vector2 pos = MoveTime > 0 ? Vector2.Lerp(From, To, Mathf.Clamp01(t / MoveTime)) : From;
            _root = Affine2D.Trs(pos.x, pos.y, 0f, Flip ? -1f : 1f, 1f);
            System.Array.Clear(_state, 0, _state.Length);
            for (int i = 0; i < _state.Length; i++) Evaluate(i, t);
            foreach (Emitter e in _emitters) Simulate(e, t, step);
            for (int i = 0; i < _state.Length; i++)
            {
                if (_state[i] != 1) continue;
                EffectNodeDef n = Def.nodes[i];
                if (n.Kind == EffectNodeKind.Sprite) DrawSprite(i, n, builder, res);
                else if (n.Kind == EffectNodeKind.Sequence) DrawSequence(i, n, t, builder, res);
                else if (n.Kind == EffectNodeKind.Trail) DrawTrail(i, n, builder, res);
                else if (n.Kind == EffectNodeKind.Spine) DrawSpine(i, n, t, builder, res);
            }
            foreach (Emitter e in _emitters)
                if (_state[e.Node] == 1) DrawParticles(e, builder, res);
            return true;
        }

        // tính ma trận và màu của node, có xét node cha; trả true nếu đang hiện
        bool Evaluate(int i, float t)
        {
            if (_state[i] == 1) return true;
            if (_state[i] == 2 || _state[i] == 3) return false;
            _state[i] = 3;
            EffectNodeDef n = Def.nodes[i];
            bool active = t >= n.t0 && (t <= n.t1 || n.loopMode == -1);
            Affine2D parent = _root;
            Color parentColor = Color.white;
            int p = n.parent;
            if (active && p >= 0 && p < _state.Length && p != i)
            {
                active = Evaluate(p, t);
                parent = _world[p];
                parentColor = _color[p];
            }
            if (!active)
            {
                _state[i] = 2;
                return false;
            }
            float dur = Mathf.Max(n.t1 - n.t0, 0.0001f);
            float u = n.loopMode == -1 ? (t - n.t0) % dur / dur : Mathf.Clamp01((t - n.t0) / dur);
            _u[i] = u;
            float sx = Base(n.baseScale, 0, 1f) * EffectCurve.Sample(n.scaleX, 2, 1, u, 1f);
            float sy = Base(n.baseScale, 1, 1f) * EffectCurve.Sample(n.scaleY, 2, 1, u, 1f);
            float rx = Base(n.baseRot, 0, 0f) + EffectCurve.Sample(n.rotX, 2, 1, u, 0f);
            float ry = Base(n.baseRot, 1, 0f) + EffectCurve.Sample(n.rotY, 2, 1, u, 0f);
            float rz = Base(n.baseRot, 2, 0f) + EffectCurve.Sample(n.rotZ, 2, 1, u, 0f);
            sx *= Mathf.Cos(ry * Mathf.Deg2Rad);
            sy *= Mathf.Cos(rx * Mathf.Deg2Rad);
            float x = EffectCurve.Has(n.posX) ? EffectCurve.Sample(n.posX, 2, 1, u, n.x) : n.x;
            float y = EffectCurve.Has(n.posY) ? EffectCurve.Sample(n.posY, 2, 1, u, n.y) : n.y;
            _world[i] = parent.Mul(Affine2D.Trs(x, y, -rz, sx, sy));
            _color[i] = parentColor * SampleColor(n.rgba, u);
            _state[i] = 1;
            return true;
        }

        // vẽ một sprite, đổi frame theo thời gian nếu có nhiều texture
        void DrawSprite(int i, EffectNodeDef n, EffectMeshBuilder builder, IEffectResources res)
        {
            if (n.tex == null || n.tex.Length == 0 || _color[i].a <= 0.002f) return;
            int frame = Mathf.Min((int)(_u[i] * n.tex.Length), n.tex.Length - 1);
            Texture tex = res.GetTexture(n.tex[frame]);
            if (!tex) return;
            float k = res.TextureScale(tex);
            float w = n.size != null && n.size.Length > 1 && n.size[0] > 0 ? n.size[0] : tex.width / k;
            float h = n.size != null && n.size.Length > 1 && n.size[1] > 0 ? n.size[1] : tex.height / k;
            builder.AddQuad(tex, _world[i], w, h, FrameUv(n.frameUVs, frame), _color[i], n.Additive);
        }

        // vẽ chuỗi frame dạng lưới mesh có uv cuộn
        void DrawSequence(int i, EffectNodeDef n, float t, EffectMeshBuilder builder, IEffectResources res)
        {
            if (_color[i].a <= 0.002f) return;
            if (n.frames == null || n.frames.Length == 0)
            {
                DrawSprite(i, n, builder, res);
                return;
            }
            EffectFrameDef frame = n.frames[Mathf.Min((int)(_u[i] * n.frames.Length), n.frames.Length - 1)];
            float lt = t - n.t0;
            foreach (EffectPartDef part in frame.parts)
            {
                Texture tex = res.GetTexture(part.texture);
                if (!tex) continue;
                float scale = part.scale != 0 ? part.scale : 1f;
                Affine2D m = _world[i].Mul(Affine2D.Trs(part.x, part.y, -part.angle, scale, scale));
                EffectMeshDef mesh = n.meshes != null && part.mesh >= 0 && part.mesh < n.meshes.Length ? n.meshes[part.mesh] : null;
                Rect uv = FrameUv(part.uv, 0);
                if (mesh == null || mesh.a < 2 || mesh.b < 2 || mesh.vertices.Length < mesh.a * mesh.b * 6)
                {
                    float k = res.TextureScale(tex);
                    builder.AddQuad(tex, m, tex.width / k, tex.height / k, uv, _color[i], n.Additive);
                    continue;
                }
                AddGrid(builder, tex, m, mesh, uv, part.speedU * lt, part.speedV * lt, _color[i], n.Additive);
            }
        }

        // thêm lưới a×b đỉnh (x, y, r, g, b, a) với uv nội suy trong khung
        static void AddGrid(EffectMeshBuilder builder, Texture tex, Affine2D m, EffectMeshDef mesh, Rect uv, float du, float dv, Color tint, bool additive)
        {
            List<int> tris = builder.Batch(tex);
            int start = builder.VertexCount, a = mesh.a, b = mesh.b;
            float[] v = mesh.vertices;
            for (int j = 0; j < b; j++)
            {
                for (int i = 0; i < a; i++)
                {
                    int k = (j * a + i) * 6;
                    var texUv = new Vector2(Mathf.Lerp(uv.xMin, uv.xMax, i / (a - 1f)) + du, Mathf.Lerp(uv.yMin, uv.yMax, j / (b - 1f)) - dv);
                    builder.AddVertex(m.Apply(v[k], v[k + 1]), texUv, tint * new Color(v[k + 2], v[k + 3], v[k + 4], v[k + 5]), additive);
                }
            }
            for (int j = 0; j < b - 1; j++)
            {
                for (int i = 0; i < a - 1; i++)
                {
                    int p = start + j * a + i;
                    tris.Add(p);
                    tris.Add(p + 1);
                    tris.Add(p + a + 1);
                    tris.Add(p + a + 1);
                    tris.Add(p + a);
                    tris.Add(p);
                }
            }
        }

        // sinh và di chuyển hạt của một bộ phát
        void Simulate(Emitter e, float t, float step)
        {
            EffectNodeDef n = Def.nodes[e.Node];
            EffectParticleDef p = e.Def;
            float lt = t - n.t0 - p.startDelay;
            float emitLife = p.emitterLife > 0 ? p.emitterLife : n.t1 - n.t0;
            int cap = Mathf.Max(p.capacity, 1);
            if (lt >= 0 && lt <= emitLife && _state[e.Node] == 1)
            {
                if (p.rate > 0) e.Acc += p.rate * step + (e.Items.Count == 0 && e.Acc == 0 ? 1f : 0f);
                else if (!e.Burst) e.Acc = cap;
                e.Burst = true;
                while (e.Acc >= 1f)
                {
                    e.Acc -= 1f;
                    if (e.Items.Count < cap) e.Items.Add(Spawn(p));
                }
            }
            for (int k = e.Items.Count - 1; k >= 0; k--)
            {
                Particle q = e.Items[k];
                q.Age += step;
                if (q.Age >= q.Life)
                {
                    e.Items.RemoveAt(k);
                    continue;
                }
                q.Vel.y -= p.gravity * step;
                q.Vel *= Mathf.Max(0f, 1f - p.drag * step);
                q.Pos += q.Vel * step;
                q.Rot += q.Spin * step;
                e.Items[k] = q;
            }
        }

        // tạo một hạt mới theo góc, tốc độ và vùng phát
        Particle Spawn(EffectParticleDef p)
        {
            float angle = (p.angle + Rand() * p.spread) * Mathf.Deg2Rad;
            float speed = p.velocity + Rand() * p.velocityRandom;
            return new Particle
            {
                Pos = new Vector2(Rand() * p.areaX, Rand() * p.areaY),
                Vel = new Vector2(Mathf.Cos(angle) * speed + p.vx, Mathf.Sin(angle) * speed + p.vy),
                Life = Mathf.Max(0.02f, p.life + Rand() * p.lifeRandom),
                Spin = p.spin + Rand() * p.spinRandom,
            };
        }

        // vẽ mọi hạt còn sống của bộ phát theo ma trận node
        void DrawParticles(Emitter e, EffectMeshBuilder builder, IEffectResources res)
        {
            EffectNodeDef n = Def.nodes[e.Node];
            if (e.Items.Count == 0 || n.tex == null || n.tex.Length == 0) return;
            Texture tex = res.GetTexture(n.tex[0]);
            if (!tex) return;
            Rect uv = FrameUv(n.frameUVs, 0);
            float k = res.TextureScale(tex);
            foreach (Particle q in e.Items)
            {
                float u = q.Age / q.Life;
                float w = EffectCurve.Sample(e.Def.sx, 2, 1, u, tex.width / k);
                float h = EffectCurve.Sample(e.Def.sy, 2, 1, u, tex.height / k);
                Color c = _color[e.Node] * SampleColor(e.Def.opacity, u);
                if (c.a <= 0.002f) continue;
                builder.AddQuad(tex, _world[e.Node].Mul(Affine2D.Trs(q.Pos.x, q.Pos.y, -q.Rot, 1f, 1f)), w, h, uv, c, n.Additive);
            }
        }

        // ghi lại vị trí đoạn vệt và vẽ dải mờ dần
        void DrawTrail(int i, EffectNodeDef n, EffectMeshBuilder builder, IEffectResources res)
        {
            if (n.trail == null || n.trail.Length < 4 || n.tex == null || n.tex.Length == 0) return;
            List<Vector3> hist = _trails[i] ??= new List<Vector3>();
            hist.Insert(0, _world[i].Apply(n.trail[2], n.trail[3]));
            hist.Insert(0, _world[i].Apply(n.trail[0], n.trail[1]));
            int max = Mathf.Max(2, n.trailCount) * 2;
            if (hist.Count > max) hist.RemoveRange(max, hist.Count - max);
            Texture tex = res.GetTexture(n.tex[0]);
            int samples = hist.Count / 2;
            if (!tex || samples < 2) return;
            List<int> tris = builder.Batch(tex);
            int start = builder.VertexCount;
            for (int k = 0; k < samples; k++)
            {
                float f = k / (samples - 1f);
                Color c = _color[i];
                c.a *= 1f - f;
                builder.AddVertex(hist[k * 2], new Vector2(f, 1f), c, n.Additive);
                builder.AddVertex(hist[k * 2 + 1], new Vector2(f, 0f), c, n.Additive);
            }
            for (int k = 0; k < samples - 1; k++)
            {
                int p = start + k * 2;
                tris.Add(p);
                tris.Add(p + 1);
                tris.Add(p + 3);
                tris.Add(p + 3);
                tris.Add(p + 2);
                tris.Add(p);
            }
        }

        // vẽ một spine lồng trong hiệu ứng
        void DrawSpine(int i, EffectNodeDef n, float t, EffectMeshBuilder builder, IEffectResources res)
        {
            if (_spines[i] == null)
            {
                SpineAsset asset = res.GetSpine(n.spine);
                if (asset == null) return;
                _spines[i] = new SpineSkeleton(SpineCache.Get(asset));
                _spineTex[i] = asset.Texture;
            }
            SpineSkeleton sk = _spines[i];
            SpineAnimation anim = sk.Data.FindAnimation(n.action) ?? (sk.Data.Animations.Count > 0 ? sk.Data.Animations[0] : null);
            float at = t - n.t0;
            if (anim != null && anim.Duration > 0) at = n.loopMode == -1 ? at % anim.Duration : Mathf.Min(at, anim.Duration);
            sk.Apply(anim, at);
            sk.UpdateWorldTransform();
            sk.BuildMesh(SpineVerts, SpineUvs, SpineColors, SpineTris);
            List<int> tris = builder.Batch(_spineTex[i]);
            int start = builder.VertexCount;
            for (int v = 0; v < SpineVerts.Count; v++) builder.AddVertex(_world[i].Apply(SpineVerts[v].x, SpineVerts[v].y), SpineUvs[v], _color[i] * SpineColors[v], false);
            for (int k = 0; k < SpineTris.Count; k++) tris.Add(start + SpineTris[k]);
        }

        // màu theo đường cong (t, r, g, b, a)
        static Color SampleColor(float[] keys, float u)
        {
            if (!EffectCurve.Has(keys)) return Color.white;
            return new Color(EffectCurve.Sample(keys, 5, 1, u, 1f), EffectCurve.Sample(keys, 5, 2, u, 1f), EffectCurve.Sample(keys, 5, 3, u, 1f), EffectCurve.Sample(keys, 5, 4, u, 1f));
        }

        // khung uv của frame, đổi gốc v từ trên xuống sang dưới lên
        static Rect FrameUv(float[] uvs, int frame)
        {
            int k = frame * 4;
            if (uvs == null || uvs.Length < 4) return new Rect(0, 0, 1, 1);
            if (uvs.Length < k + 4) k = 0;
            return Rect.MinMaxRect(uvs[k], 1f - uvs[k + 3], uvs[k + 2], 1f - uvs[k + 1]);
        }

        // giá trị mảng gốc, mặc định khi thiếu
        static float Base(float[] a, int i, float fallback) => a != null && a.Length > i ? a[i] : fallback;

        // số ngẫu nhiên trong [-1, 1]
        float Rand() => (float)(_rng.NextDouble() * 2.0 - 1.0);
    }
}
