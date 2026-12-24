using System.Collections.Generic;
using UnityEngine;

namespace DragonBallDemo
{
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class RangeView : MonoBehaviour
    {
        const int Segments = 48;
        static readonly Color32 BodyColor = new(190, 205, 230, 140);
        static readonly Color32 RangeColor = new(255, 210, 76, 215);
        static readonly Color32 AreaFill = new(255, 64, 50, 42);
        static readonly Color32 AreaEdge = new(255, 90, 76, 205);

        [SerializeField] private MeshFilter _meshFilter;

        readonly List<Vector3> _verts = new();
        readonly List<Color32> _colors = new();
        readonly List<int> _tris = new();
        readonly List<Vector2> _poly = new();
        Mesh _mesh;

        // tạo mesh động
        public void StartClass()
        {
            _mesh = new Mesh { name = "RangeView" };
            _mesh.MarkDynamic();
            _meshFilter.sharedMesh = _mesh;
        }

        // xoá hết hình đang vẽ
        public void Clear()
        {
            if (_mesh) _mesh.Clear();
        }

        // vẽ thân hai bên, vòng tầm đánh quanh người ra chiêu và vùng sát thương nếu đang có
        public void Draw(Vector2 caster, float casterR, Vector2 target, float targetR, float range, SkillMove mv, bool area, Vector2 origin, int dir, Vector2 aim)
        {
            _verts.Clear();
            _colors.Clear();
            _tris.Clear();
            Ring(caster, casterR, 1.5f, BodyColor, false);
            Ring(target, targetR, 1.5f, BodyColor, false);
            if (range >= 0 && range < 1000) Ring(caster, casterR + range, 2.5f, RangeColor, true);
            if (area && mv != null && BuildArea(mv, origin, dir, aim))
            {
                Fill(AreaFill);
                Outline(AreaEdge);
            }
            _mesh.Clear();
            _mesh.SetVertices(_verts);
            _mesh.SetColors(_colors);
            _mesh.SetTriangles(_tris, 0, false);
            _mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 100000f);
        }

        // đa giác vùng sát thương theo hình học của skill
        bool BuildArea(SkillMove mv, Vector2 o, int dir, Vector2 aim)
        {
            _poly.Clear();
            switch (mv.geo)
            {
                case "rect":
                    float h = mv.ang * 0.5f, x1 = o.x + dir * mv.ext;
                    _poly.Add(new Vector2(o.x, o.y - h));
                    _poly.Add(new Vector2(x1, o.y - h));
                    _poly.Add(new Vector2(x1, o.y + h));
                    _poly.Add(new Vector2(o.x, o.y + h));
                    return true;
                case "sector":
                    float a = mv.ang * Mathf.Deg2Rad * 0.5f, b = dir > 0 ? 0f : Mathf.PI;
                    _poly.Add(o);
                    for (int i = 0; i <= Segments / 2; i++) _poly.Add(o + Dir(b - a + 2f * a * i / (Segments / 2)) * mv.ext);
                    return true;
                case "circle":
                    Circle(aim, mv.ext);
                    return true;
                case "circlemine":
                    Circle(o, mv.ext);
                    return true;
                default:
                    return false;
            }
        }

        // đa giác hình tròn
        void Circle(Vector2 c, float r)
        {
            for (int i = 0; i < Segments; i++) _poly.Add(c + Dir(Mathf.PI * 2f * i / Segments) * r);
        }

        // vòng tròn dạng dải, tuỳ chọn nét đứt
        void Ring(Vector2 c, float r, float width, Color32 color, bool dashed)
        {
            for (int i = 0; i < Segments; i++)
            {
                if (dashed && (i & 1) == 1) continue;
                Vector2 d0 = Dir(Mathf.PI * 2f * i / Segments), d1 = Dir(Mathf.PI * 2f * (i + 1) / Segments);
                Quad(c + d0 * (r - width), c + d0 * (r + width), c + d1 * (r + width), c + d1 * (r - width), color);
            }
        }

        // tô kín đa giác lồi theo hình quạt
        void Fill(Color32 color)
        {
            int start = _verts.Count;
            foreach (Vector2 p in _poly) Add(p, color);
            for (int i = 1; i + 1 < _poly.Count; i++)
            {
                _tris.Add(start);
                _tris.Add(start + i);
                _tris.Add(start + i + 1);
            }
        }

        // viền đa giác
        void Outline(Color32 color)
        {
            for (int i = 0; i < _poly.Count; i++)
            {
                Vector2 a = _poly[i], b = _poly[(i + 1) % _poly.Count], n = Vector2.Perpendicular((b - a).normalized) * 1.5f;
                Quad(a - n, a + n, b + n, b - n, color);
            }
        }

        // thêm một tứ giác (material sprite tắt cull nên không cần mặt sau)
        void Quad(Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color32 color)
        {
            int i = _verts.Count;
            Add(a, color);
            Add(b, color);
            Add(c, color);
            Add(d, color);
            _tris.Add(i);
            _tris.Add(i + 1);
            _tris.Add(i + 2);
            _tris.Add(i);
            _tris.Add(i + 2);
            _tris.Add(i + 3);
        }

        // thêm một đỉnh
        void Add(Vector2 p, Color32 color)
        {
            _verts.Add(p);
            _colors.Add(color);
        }

        // vector đơn vị theo góc
        static Vector2 Dir(float a) => new(Mathf.Cos(a), Mathf.Sin(a));

        // huỷ mesh động
        void OnDestroy()
        {
            if (_mesh) Destroy(_mesh);
        }

#if UNITY_EDITOR
        // tự gán mesh filter
        void OnValidate()
        {
            if (!_meshFilter) TryGetComponent(out _meshFilter);
        }
#endif
    }
}
