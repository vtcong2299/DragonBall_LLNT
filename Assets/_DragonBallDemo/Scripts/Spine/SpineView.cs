using System;
using System.Collections.Generic;
using UnityEngine;
using Vtcong.Core;

namespace DragonBallDemo
{
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class SpineView : CustomBehaviour, ILateUpdateBehaviour
    {
        static readonly int MainTex = Shader.PropertyToID("_MainTex");

        [SerializeField] private MeshFilter _meshFilter;
        [SerializeField] private MeshRenderer _meshRenderer;
        [SerializeField] private Vector2 _fitSize = new(9f, 7f);

        [NonSerialized] public float Speed = 1f;
        [NonSerialized] public float Alpha = 1f;

        readonly List<Vector3> _verts = new();
        readonly List<Vector2> _uvs = new();
        readonly List<Color32> _colors = new();
        readonly List<int> _tris = new();
        Mesh _mesh;
        MaterialPropertyBlock _block;
        SpineSkeleton _skeleton;
        SpineAnimation _anim;
        SpineAnimation _idle;
        float _time;
        bool _once;
        bool _flip;
        Vector2 _stagePos;
        float _bodyWidth;

        public SpineSkeletonData CurrentData => _skeleton?.Data;
        public string CurrentAnimation => _anim?.Name;
        public int VertexCount => _verts.Count;
        public bool HasSkeleton => _skeleton != null;
        public bool IsPlayingOnce => _once;
        public Vector2 StagePos => _stagePos;
        public bool Flip => _flip;
        public float BodyWidth => _bodyWidth;

        // tạo mesh động và property block
        public void StartClass()
        {
            _mesh = new Mesh { name = "SpineView" };
            _mesh.MarkDynamic();
            _meshFilter.sharedMesh = _mesh;
            _block = new MaterialPropertyBlock();
        }

        // nạp một bộ spine, phát idle và tuỳ chọn căn khung
        public SpineSkeletonData SetInfo(SpineAsset asset, bool fit = true)
        {
            SpineSkeletonData data = SpineCache.Get(asset);
            _skeleton = new SpineSkeleton(data);
            _block.SetTexture(MainTex, asset.Texture);
            _meshRenderer.SetPropertyBlock(_block);
            _idle = data.FindAnimation("idle") ?? (data.Animations.Count > 0 ? data.Animations[0] : null);
            _anim = _idle;
            _once = false;
            _time = 0;
            Alpha = 1f;
            Refresh();
            _bodyWidth = Width();
            if (fit) FitToView();
            return data;
        }

        // phát animation theo tên, lặp vô hạn
        public void Play(string animName)
        {
            if (_skeleton == null) return;
            _anim = _skeleton.Data.FindAnimation(animName);
            _once = false;
            _time = 0;
        }

        // phát animation một lần rồi quay về idle
        public void PlayOnce(string animName)
        {
            if (_skeleton == null) return;
            SpineAnimation anim = _skeleton.Data.FindAnimation(animName);
            if (anim == null) return;
            _anim = anim;
            _once = true;
            _time = 0;
        }

        // thời lượng animation theo tên, 0 nếu không có
        public float AnimationDuration(string animName)
        {
            SpineAnimation anim = _skeleton?.Data.FindAnimation(animName);
            return anim != null ? anim.Duration : 0f;
        }

        // có animation tên này hay không
        public bool HasAnimation(string animName) => _skeleton != null && _skeleton.Data.FindAnimation(animName) != null;

        // ẩn nhân vật đang hiển thị
        public void Clear()
        {
            _skeleton = null;
            _verts.Clear();
            _mesh.Clear();
        }

        // đặt nhân vật lên sân khấu theo toạ độ pixel, có lật hướng, nhấc cao và phóng to
        public void PlaceAt(Vector2 stagePos, float stageScale, bool flip, float lift = 0f, float scale = 1f)
        {
            _stagePos = stagePos;
            _flip = flip;
            float s = stageScale * scale;
            transform.localPosition = new Vector3(stagePos.x * stageScale, (stagePos.y + lift) * stageScale, 0f);
            transform.localScale = new Vector3(flip ? -s : s, s, 1f);
        }

        // toạ độ sân khấu của bone; foot là gốc nhân vật
        public Vector2 GetBoneOnStage(string bone)
        {
            if (_skeleton == null || string.IsNullOrEmpty(bone) || bone == "foot") return _stagePos;
            if (!_skeleton.TryGetBone(bone, out Vector2 p)) p = new Vector2(0f, Height() * (bone == "head" ? 0.85f : 0.5f));
            return _stagePos + new Vector2(_flip ? -p.x : p.x, p.y);
        }

        // chạy animation mỗi frame
        public void OnBehaviourLateUpdate(float dt)
        {
            if (_skeleton == null) return;
            _time += dt * Speed;
            if (_once && _anim != null && _time >= _anim.Duration)
            {
                _once = false;
                _anim = _idle;
                _time = 0;
            }
            Refresh();
        }

        // tính pose tại thời điểm hiện tại và đẩy vào mesh
        void Refresh()
        {
            float t = _anim != null && _anim.Duration > 0 ? (_once ? Mathf.Min(_time, _anim.Duration) : _time % _anim.Duration) : 0;
            _skeleton.Apply(_anim, t);
            _skeleton.UpdateWorldTransform();
            _skeleton.BuildMesh(_verts, _uvs, _colors, _tris);
            _mesh.Clear();
            _mesh.SetVertices(_verts);
            _mesh.SetUVs(0, _uvs);
            if (Alpha < 1f)
                for (int i = 0; i < _colors.Count; i++)
                {
                    Color32 c = _colors[i];
                    c.a = (byte)(c.a * Alpha);
                    _colors[i] = c;
                }
            _mesh.SetColors(_colors);
            _mesh.SetTriangles(_tris, 0, false);
            _mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 100000f);
        }

        // bề rộng pixel của pose hiện tại
        float Width()
        {
            if (_verts.Count == 0) return 0f;
            float min = _verts[0].x, max = min;
            foreach (Vector3 v in _verts)
            {
                min = Mathf.Min(min, v.x);
                max = Mathf.Max(max, v.x);
            }
            return max - min;
        }

        // chiều cao pixel của pose hiện tại
        float Height()
        {
            float max = 0;
            foreach (Vector3 v in _verts) max = Mathf.Max(max, v.y);
            return max;
        }

        // co giãn và đặt tâm nhân vật vào khung xem
        void FitToView()
        {
            _flip = false;
            if (_verts.Count == 0) return;
            Vector2 min = _verts[0], max = _verts[0];
            for (int i = 1; i < _verts.Count; i++)
            {
                min = Vector2.Min(min, _verts[i]);
                max = Vector2.Max(max, _verts[i]);
            }
            Vector2 size = Vector2.Max(max - min, Vector2.one);
            float scale = Mathf.Min(_fitSize.x / size.x, _fitSize.y / size.y);
            Vector2 center = (min + max) * 0.5f;
            transform.localScale = new Vector3(scale, scale, 1f);
            transform.localPosition = new Vector3(-center.x * scale, -center.y * scale, 0f);
        }

        // huỷ mesh động
        void OnDestroy()
        {
            if (_mesh) Destroy(_mesh);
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
