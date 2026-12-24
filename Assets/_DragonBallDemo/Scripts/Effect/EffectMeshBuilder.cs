using System;
using System.Collections.Generic;
using UnityEngine;

namespace DragonBallDemo
{
    public struct Affine2D
    {
        public float A, B, C, D, X, Y;

        public static readonly Affine2D Identity = new() { A = 1, D = 1 };

        // tạo ma trận dời, xoay (độ, ngược chiều kim đồng hồ), co giãn
        public static Affine2D Trs(float x, float y, float degrees, float sx, float sy)
        {
            float r = degrees * Mathf.Deg2Rad, cos = Mathf.Cos(r), sin = Mathf.Sin(r);
            return new Affine2D { A = cos * sx, B = -sin * sy, C = sin * sx, D = cos * sy, X = x, Y = y };
        }

        // nhân hai ma trận: this * m
        public Affine2D Mul(Affine2D m) => new()
        {
            A = A * m.A + B * m.C,
            B = A * m.B + B * m.D,
            C = C * m.A + D * m.C,
            D = C * m.B + D * m.D,
            X = A * m.X + B * m.Y + X,
            Y = C * m.X + D * m.Y + Y,
        };

        // biến đổi một điểm
        public Vector3 Apply(float x, float y) => new(A * x + B * y + X, C * x + D * y + Y, 0f);
    }

    public class EffectMeshBuilder
    {
        public readonly List<Vector3> Verts = new();
        public readonly List<Vector2> Uvs = new();
        public readonly List<Color> Colors = new();
        public readonly List<Vector2> Blend = new();
        readonly List<Texture> _textures = new();
        readonly List<List<int>> _tris = new();
        int _batches;

        public int VertexCount => Verts.Count;
        public int BatchCount => _batches;

        // xoá dữ liệu frame trước
        public void Clear()
        {
            Verts.Clear();
            Uvs.Clear();
            Colors.Clear();
            Blend.Clear();
            for (int i = 0; i < _batches; i++) _tris[i].Clear();
            _batches = 0;
        }

        // lấy danh sách tam giác của texture, mở lô mới khi texture đổi
        public List<int> Batch(Texture tex)
        {
            if (_batches > 0 && _textures[_batches - 1] == tex) return _tris[_batches - 1];
            if (_tris.Count == _batches)
            {
                _tris.Add(new List<int>());
                _textures.Add(null);
            }
            _textures[_batches] = tex;
            return _tris[_batches++];
        }

        // thêm một đỉnh có màu và cờ cộng sáng
        public int AddVertex(Vector3 p, Vector2 uv, Color c, bool additive)
        {
            Verts.Add(p);
            Uvs.Add(uv);
            Colors.Add(c);
            Blend.Add(new Vector2(additive ? 0f : 1f, 0f));
            return Verts.Count - 1;
        }

        // thêm một quad đã biến đổi theo ma trận
        public void AddQuad(Texture tex, Affine2D m, float w, float h, Rect uv, Color c, bool additive)
        {
            List<int> tris = Batch(tex);
            float hw = w * 0.5f, hh = h * 0.5f;
            int i0 = AddVertex(m.Apply(-hw, -hh), new Vector2(uv.xMin, uv.yMin), c, additive);
            AddVertex(m.Apply(hw, -hh), new Vector2(uv.xMax, uv.yMin), c, additive);
            AddVertex(m.Apply(hw, hh), new Vector2(uv.xMax, uv.yMax), c, additive);
            AddVertex(m.Apply(-hw, hh), new Vector2(uv.xMin, uv.yMax), c, additive);
            tris.Add(i0);
            tris.Add(i0 + 1);
            tris.Add(i0 + 2);
            tris.Add(i0 + 2);
            tris.Add(i0 + 3);
            tris.Add(i0);
        }

        // đẩy dữ liệu vào mesh, mỗi lô texture một submesh
        public void Apply(Mesh mesh, Func<Texture, Material> materialOf, List<Material> materials)
        {
            mesh.Clear();
            materials.Clear();
            if (Verts.Count == 0) return;
            mesh.SetVertices(Verts);
            mesh.SetUVs(0, Uvs);
            mesh.SetUVs(1, Blend);
            mesh.SetColors(Colors);
            mesh.subMeshCount = _batches;
            for (int i = 0; i < _batches; i++)
            {
                mesh.SetTriangles(_tris[i], i, false);
                materials.Add(materialOf(_textures[i]));
            }
            mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 100000f);
        }
    }
}
