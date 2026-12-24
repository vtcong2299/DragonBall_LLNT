using System.Collections.Generic;
using UnityEngine;

namespace DragonBallDemo
{
    public class SpineSkeleton
    {
        public readonly SpineSkeletonData Data;

        readonly float[] _x, _y, _rot, _sx, _sy;
        readonly float[] _a, _b, _c, _d, _wx, _wy;
        readonly SpineAttachment[] _attachment;
        readonly Color[] _color;
        readonly int[] _drawOrder;
        readonly Dictionary<SpineMeshAttachment, float[]> _deform = new();
        readonly HashSet<SpineMeshAttachment> _deformed = new();
        float[] _world = new float[256];

        // tạo pose runtime từ dữ liệu skeleton
        public SpineSkeleton(SpineSkeletonData data)
        {
            Data = data;
            int bones = data.Bones.Count, slots = data.Slots.Count;
            _x = new float[bones];
            _y = new float[bones];
            _rot = new float[bones];
            _sx = new float[bones];
            _sy = new float[bones];
            _a = new float[bones];
            _b = new float[bones];
            _c = new float[bones];
            _d = new float[bones];
            _wx = new float[bones];
            _wy = new float[bones];
            _attachment = new SpineAttachment[slots];
            _color = new Color[slots];
            _drawOrder = new int[slots];
            SetToSetupPose();
        }

        // đưa bone và slot về tư thế gốc
        public void SetToSetupPose()
        {
            for (int i = 0; i < Data.Bones.Count; i++)
            {
                SpineBoneData b = Data.Bones[i];
                _x[i] = b.X;
                _y[i] = b.Y;
                _rot[i] = b.Rotation;
                _sx[i] = b.ScaleX;
                _sy[i] = b.ScaleY;
            }
            for (int i = 0; i < Data.Slots.Count; i++)
            {
                _attachment[i] = Data.GetAttachment(i, Data.Slots[i].Attachment);
                _color[i] = Data.Slots[i].Color;
                _drawOrder[i] = i;
            }
            _deformed.Clear();
        }

        // áp animation tại thời điểm cho trước lên tư thế gốc
        public void Apply(SpineAnimation anim, float time)
        {
            SetToSetupPose();
            if (anim == null) return;
            for (int t = 0; t < anim.Timelines.Count; t++) ApplyTimeline(anim.Timelines[t], time);
        }

        // áp một timeline
        void ApplyTimeline(SpineTimeline tl, float time)
        {
            List<SpineKey> keys = tl.Keys;
            if (time < keys[0].Time) return;
            int i = keys.Count - 1;
            while (i > 0 && keys[i].Time > time) i--;
            SpineKey k0 = keys[i];
            SpineKey k1 = i + 1 < keys.Count ? keys[i + 1] : null;
            float p = 0;
            if (k1 != null && k1.Time > k0.Time)
            {
                p = (time - k0.Time) / (k1.Time - k0.Time);
                if (k0.Curve != null) p = k0.Curve.Apply(p);
            }
            int idx = tl.Index;
            switch (tl.Type)
            {
                case SpineTimelineType.Rotate:
                    float angle = k0.A;
                    if (k1 != null) angle += Mathf.DeltaAngle(k0.A, k1.A) * p;
                    _rot[idx] = Data.Bones[idx].Rotation + angle;
                    break;
                case SpineTimelineType.Translate:
                    _x[idx] = Data.Bones[idx].X + Lerp(k0.A, k1, true, p);
                    _y[idx] = Data.Bones[idx].Y + Lerp(k0.B, k1, false, p);
                    break;
                case SpineTimelineType.Scale:
                    _sx[idx] = Data.Bones[idx].ScaleX * Lerp(k0.A, k1, true, p);
                    _sy[idx] = Data.Bones[idx].ScaleY * Lerp(k0.B, k1, false, p);
                    break;
                case SpineTimelineType.Attachment:
                    _attachment[idx] = Data.GetAttachment(idx, k0.Name);
                    break;
                case SpineTimelineType.Color:
                    _color[idx] = k1 == null ? new Color(k0.A, k0.B, k0.C, k0.D) : new Color(k0.A + (k1.A - k0.A) * p, k0.B + (k1.B - k0.B) * p, k0.C + (k1.C - k0.C) * p, k0.D + (k1.D - k0.D) * p);
                    break;
                case SpineTimelineType.Deform:
                    ApplyDeform(tl, k0, k1, p);
                    break;
                case SpineTimelineType.DrawOrder:
                    if (k0.DrawOrder != null) k0.DrawOrder.CopyTo(_drawOrder, 0);
                    break;
            }
        }

        // nội suy x hoặc y giữa 2 key
        static float Lerp(float v0, SpineKey k1, bool first, float p) => k1 == null ? v0 : v0 + ((first ? k1.A : k1.B) - v0) * p;

        // nội suy đỉnh mesh giữa 2 key deform
        void ApplyDeform(SpineTimeline tl, SpineKey k0, SpineKey k1, float p)
        {
            var mesh = (SpineMeshAttachment)tl.Attachment;
            if (!_deform.TryGetValue(mesh, out float[] buf)) _deform[mesh] = buf = new float[mesh.DeformLength];
            float[] a = k0.Vertices;
            if (k1 == null) a.CopyTo(buf, 0);
            else for (int i = 0; i < buf.Length; i++) buf[i] = a[i] + (k1.Vertices[i] - a[i]) * p;
            _deformed.Add(mesh);
        }

        // tính ma trận thế giới cho mọi bone
        public void UpdateWorldTransform()
        {
            for (int i = 0; i < Data.Bones.Count; i++)
            {
                float rad = _rot[i] * Mathf.Deg2Rad, cos = Mathf.Cos(rad), sin = Mathf.Sin(rad);
                float la = cos * _sx[i], lb = -sin * _sy[i], lc = sin * _sx[i], ld = cos * _sy[i];
                int p = Data.Bones[i].Parent;
                if (p < 0)
                {
                    _a[i] = la;
                    _b[i] = lb;
                    _c[i] = lc;
                    _d[i] = ld;
                    _wx[i] = _x[i];
                    _wy[i] = _y[i];
                    continue;
                }
                _wx[i] = _a[p] * _x[i] + _b[p] * _y[i] + _wx[p];
                _wy[i] = _c[p] * _x[i] + _d[p] * _y[i] + _wy[p];
                _a[i] = _a[p] * la + _b[p] * lc;
                _b[i] = _a[p] * lb + _b[p] * ld;
                _c[i] = _c[p] * la + _d[p] * lc;
                _d[i] = _c[p] * lb + _d[p] * ld;
            }
        }

        // lấy toạ độ thế giới của bone theo tên
        public bool TryGetBone(string name, out Vector2 position)
        {
            for (int i = 0; i < Data.Bones.Count; i++)
            {
                if (Data.Bones[i].Name != name) continue;
                position = new Vector2(_wx[i], _wy[i]);
                return true;
            }
            position = Vector2.zero;
            return false;
        }

        // ghi đỉnh, uv, màu, tam giác của mọi slot theo draw order
        public void BuildMesh(List<Vector3> verts, List<Vector2> uvs, List<Color32> colors, List<int> tris)
        {
            verts.Clear();
            uvs.Clear();
            colors.Clear();
            tris.Clear();
            for (int o = 0; o < _drawOrder.Length; o++)
            {
                int s = _drawOrder[o];
                SpineAttachment att = _attachment[s];
                if (att == null) continue;
                Color col = _color[s] * att.Color;
                if (col.a <= 0.001f) continue;
                Color32 c32 = col;
                int bone = Data.Slots[s].Bone, start = verts.Count;
                if (att is SpineRegionAttachment region)
                {
                    float[] off = region.Offset;
                    for (int v = 0; v < 4; v++)
                    {
                        float ox = off[v * 2], oy = off[v * 2 + 1];
                        verts.Add(new Vector3(ox * _a[bone] + oy * _b[bone] + _wx[bone], ox * _c[bone] + oy * _d[bone] + _wy[bone]));
                        uvs.Add(region.Uvs[v]);
                        colors.Add(c32);
                    }
                    tris.Add(start);
                    tris.Add(start + 1);
                    tris.Add(start + 2);
                    tris.Add(start + 2);
                    tris.Add(start + 3);
                    tris.Add(start);
                    continue;
                }
                var mesh = (SpineMeshAttachment)att;
                ComputeMeshVertices(mesh, bone);
                for (int v = 0; v < mesh.VertexCount; v++)
                {
                    verts.Add(new Vector3(_world[v * 2], _world[v * 2 + 1]));
                    uvs.Add(mesh.Uvs[v]);
                    colors.Add(c32);
                }
                for (int t = 0; t < mesh.Triangles.Length; t++) tris.Add(start + mesh.Triangles[t]);
            }
        }

        // tính toạ độ thế giới của đỉnh mesh có hoặc không có trọng số
        void ComputeMeshVertices(SpineMeshAttachment mesh, int slotBone)
        {
            if (_world.Length < mesh.VertexCount * 2) _world = new float[mesh.VertexCount * 2];
            float[] deform = _deformed.Contains(mesh) ? _deform[mesh] : null;
            if (mesh.Bones == null)
            {
                float[] local = deform ?? mesh.Vertices;
                for (int v = 0; v < mesh.VertexCount; v++)
                {
                    float x = local[v * 2], y = local[v * 2 + 1];
                    _world[v * 2] = x * _a[slotBone] + y * _b[slotBone] + _wx[slotBone];
                    _world[v * 2 + 1] = x * _c[slotBone] + y * _d[slotBone] + _wy[slotBone];
                }
                return;
            }
            int bi = 0, wi = 0, fi = 0;
            for (int v = 0; v < mesh.VertexCount; v++)
            {
                float wx = 0, wy = 0;
                int count = mesh.Bones[bi++];
                for (int n = 0; n < count; n++, wi += 3, fi += 2)
                {
                    int b = mesh.Bones[bi++];
                    float vx = mesh.Vertices[wi], vy = mesh.Vertices[wi + 1], w = mesh.Vertices[wi + 2];
                    if (deform != null)
                    {
                        vx += deform[fi];
                        vy += deform[fi + 1];
                    }
                    wx += (vx * _a[b] + vy * _b[b] + _wx[b]) * w;
                    wy += (vx * _c[b] + vy * _d[b] + _wy[b]) * w;
                }
                _world[v * 2] = wx;
                _world[v * 2 + 1] = wy;
            }
        }
    }
}
