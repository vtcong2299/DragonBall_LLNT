using System;
using System.Collections.Generic;
using UnityEngine;
using Vtcong.Core;

namespace DragonBallDemo
{
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class EffectView : CustomBehaviour, ILateUpdateBehaviour, IEffectResources
    {
        static readonly Dictionary<int, EffectDef> Defs = new();

        [SerializeField] private MeshFilter _meshFilter;
        [SerializeField] private MeshRenderer _meshRenderer;
        [SerializeField] private Material _baseMaterial;
        [SerializeField] private DemoCatalogData _catalog;

        [NonSerialized] public float Speed = 1f;

        readonly List<EffectInstance> _active = new();
        readonly EffectMeshBuilder _builder = new();
        readonly Dictionary<Texture, Material> _materials = new();
        readonly List<Material> _materialList = new();
        Func<Texture, Material> _materialOf;
        Mesh _mesh;
        float _time;
        int _seed;

        public int ActiveCount => _active.Count;
        public int VertexCount => _builder.VertexCount;
        public float Time => _time;

        // tạo mesh động
        public void StartClass()
        {
            _mesh = new Mesh { name = "EffectView" };
            _mesh.MarkDynamic();
            _meshFilter.sharedMesh = _mesh;
            _materialOf = MaterialOf;
        }

        // đọc định nghĩa hiệu ứng theo id, dùng chung cache
        public EffectDef GetDef(int id)
        {
            if (Defs.TryGetValue(id, out EffectDef def)) return def;
            EffectInfo info = _catalog.GetEffect(id);
            def = info != null && info.Json ? EffectDef.Parse(info.Json.text) : null;
            Defs[id] = def;
            return def;
        }

        // phát hiệu ứng tại toạ độ sân khấu sau một khoảng trễ
        public EffectInstance Play(int id, Vector2 pos, float delay, bool loop = false, bool flip = false)
        {
            EffectDef def = GetDef(id);
            if (def == null) return null;
            var inst = new EffectInstance(def, ++_seed) { Start = _time + delay, From = pos, To = pos, Loop = loop, Flip = flip };
            _active.Add(inst);
            return inst;
        }

        // phát hiệu ứng bay từ điểm này sang điểm khác rồi tắt khi tới nơi
        public EffectInstance PlayMoving(int id, Vector2 from, Vector2 to, float delay, float moveTime, bool flip = false)
        {
            EffectInstance inst = Play(id, from, delay, true, flip);
            if (inst == null) return null;
            inst.To = to;
            inst.MoveTime = moveTime;
            inst.MaxLife = moveTime;
            return inst;
        }

        // dừng mọi hiệu ứng đang chạy
        public void Clear()
        {
            _active.Clear();
            _builder.Clear();
            if (_mesh) _mesh.Clear();
        }

        // chạy và vẽ lại mọi hiệu ứng mỗi frame
        public void OnBehaviourLateUpdate(float dt)
        {
            _time += dt * Speed;
            _builder.Clear();
            for (int i = _active.Count - 1; i >= 0; i--)
                if (!_active[i].Update(_time, _builder, this)) _active.RemoveAt(i);
            _builder.Apply(_mesh, _materialOf, _materialList);
            _meshRenderer.SetSharedMaterials(_materialList);
        }

        // tìm texture hiệu ứng theo tên
        public Texture GetTexture(string name) => _catalog.GetFxTexture(name);

        // texture HD thì kích thước vẽ chia lại theo ảnh gốc
        public float TextureScale(Texture tex) => _catalog.TextureScale(tex);

        // tìm spine theo id cho node spine trong hiệu ứng
        public SpineAsset GetSpine(string id) => _catalog.GetSpine(id);

        // material theo texture, tạo một lần từ material gốc
        Material MaterialOf(Texture tex)
        {
            if (_materials.TryGetValue(tex, out Material mat)) return mat;
            mat = new Material(_baseMaterial) { name = "Effect_" + tex.name, mainTexture = tex };
            _materials[tex] = mat;
            return mat;
        }

        // huỷ mesh và material tạo lúc chạy
        void OnDestroy()
        {
            if (_mesh) Destroy(_mesh);
            foreach (Material m in _materials.Values) Destroy(m);
        }

#if UNITY_EDITOR
        // tự gán mesh filter và renderer
        void OnValidate()
        {
            if (!_meshFilter) TryGetComponent(out _meshFilter);
            if (!_meshRenderer) TryGetComponent(out _meshRenderer);
        }
#endif
    }
}
