using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Vtcong.Core;
using Vtcong.Pool;

namespace DragonBallDemo
{
    public class UILayoutView : CustomBehaviour, ILateUpdateBehaviour
    {
        const float Fps = 60f;
        static readonly int OutlineWidth = Shader.PropertyToID("_OutlineWidth");
        static readonly int OutlineColor = Shader.PropertyToID("_OutlineColor");
        static readonly int UnderlayColor = Shader.PropertyToID("_UnderlayColor");
        static readonly int UnderlayOffsetX = Shader.PropertyToID("_UnderlayOffsetX");
        static readonly int UnderlayOffsetY = Shader.PropertyToID("_UnderlayOffsetY");

        [SerializeField] private DemoCatalogData _catalog;
        [SerializeField] private RectTransform _frame;
        [SerializeField] private RectTransform _root;
        [SerializeField] private LayoutNodeItem _nodePrefab;
        [SerializeField] private TMP_FontAsset _gameFont;

        readonly List<LayoutNodeItem> _items = new();
        readonly Dictionary<string, Sprite> _sprites = new();
        readonly Dictionary<long, Material> _fontMats = new();
        readonly List<Vector2> _pos = new();
        readonly List<Vector2> _scale = new();
        readonly List<float> _rot = new();
        readonly List<float> _alpha = new();
        readonly List<bool> _touched = new();
        TimelineDef _timeline;
        float _time;
        bool _playing;

        public int NodeCount => _items.Count;
        public bool HasTimeline => _timeline != null && _timeline.tracks != null && _timeline.tracks.Length > 0;
        public bool IsPlaying => _playing;
        public IReadOnlyList<LayoutNodeItem> Items => _items;

        // tạo pool node layout và ẩn khung
        public void StartClass()
        {
            VtcFastPool.CreatePool(_nodePrefab.gameObject, 128);
            _root.gameObject.SetActive(false);
        }

        // dựng lại một màn hình UI gốc trong khung xem
        public LayoutDef Show(LayoutInfo info)
        {
            Clear();
            LayoutDef def = LayoutDef.Parse(info.Layout.text);
            _timeline = info.Timeline ? TimelineDef.Parse(info.Timeline.text) : null;
            _root.gameObject.SetActive(true);
            _root.sizeDelta = new Vector2(def.width, def.height);
            Vector2 box = _frame.rect.size;
            float scale = Mathf.Min(box.x / Mathf.Max(def.width, 1f), box.y / Mathf.Max(def.height, 1f));
            _root.localScale = new Vector3(scale, scale, 1f);
            for (int i = 0; i < def.nodes.Length; i++)
            {
                LayoutNodeDef n = def.nodes[i];
                RectTransform parent = n.parent >= 0 && n.parent < i ? _items[n.parent].Rect : _root;
                var item = VtcFastPool.GetPool<LayoutNodeItem>(_nodePrefab.gameObject, parent);
                item.transform.SetAsLastSibling();
                item.SetInfo(n, SpriteOf(n), _gameFont, FontMaterialOf(n));
                _items.Add(item);
            }
            return def;
        }

        // bật / tắt animation timeline của màn hình
        public void ToggleTimeline()
        {
            if (!HasTimeline) return;
            _playing = !_playing;
            _time = 0;
            if (!_playing) ResetNodes();
        }

        // trả mọi node về pool và ẩn khung
        public void Clear()
        {
            for (int i = _items.Count - 1; i >= 0; i--) VtcFastPool.ReturnPool(_items[i]);
            _items.Clear();
            _timeline = null;
            _playing = false;
            _root.gameObject.SetActive(false);
        }

        // chạy timeline: dời, co giãn, xoay, mờ, ẩn hiện theo frame
        public void OnBehaviourLateUpdate(float dt)
        {
            if (!_playing) return;
            _time += dt;
            TimelineAnimDef anim = _timeline.anims != null && _timeline.anims.Length > 0 ? _timeline.anims[0] : null;
            float start = anim != null ? anim.start : 0f, end = anim != null ? anim.end : 60f;
            float frame = start + _time * Fps % Mathf.Max(1f, end - start);
            PrepareBuffers();
            foreach (TimelineTrackDef track in _timeline.tracks) ApplyTrack(track, frame);
            for (int i = 0; i < _items.Count; i++)
                if (_touched[i]) _items[i].ApplyTransform(_pos[i], _scale[i], _rot[i], _alpha[i]);
        }

        // nạp giá trị gốc của từng node trước khi áp track
        void PrepareBuffers()
        {
            _pos.Clear();
            _scale.Clear();
            _rot.Clear();
            _alpha.Clear();
            _touched.Clear();
            foreach (LayoutNodeItem item in _items)
            {
                _pos.Add(item.BasePos);
                _scale.Add(item.BaseScale);
                _rot.Add(item.BaseRot);
                _alpha.Add(1f);
                _touched.Add(false);
            }
        }

        // áp một track lên node tương ứng tại frame cho trước
        void ApplyTrack(TimelineTrackDef track, float frame)
        {
            int i = track.node;
            if (i < 0 || i >= _items.Count || track.f == null || track.f.Length == 0) return;
            _touched[i] = true;
            if (track.prop == "Position") _pos[i] = new Vector2(SampleTrack(track, frame, 0), SampleTrack(track, frame, 1));
            else if (track.prop == "Scale") _scale[i] = new Vector2(SampleTrack(track, frame, 0), SampleTrack(track, frame, 1));
            else if (track.prop == "RotationSkew") _rot[i] = SampleTrack(track, frame, 0);
            else if (track.prop == "Alpha") _alpha[i] = SampleTrack(track, frame, 0) / 255f;
            else if (track.prop == "VisibleForFrame") _items[i].gameObject.SetActive(SampleStep(track, frame) > 0.5f);
        }

        // nội suy tuyến tính giá trị track theo frame
        static float SampleTrack(TimelineTrackDef t, float frame, int channel)
        {
            int stride = Mathf.Max(1, t.v.Length / t.f.Length);
            if (frame <= t.f[0]) return t.v[channel];
            for (int k = 1; k < t.f.Length; k++)
            {
                if (frame > t.f[k]) continue;
                float span = t.f[k] - t.f[k - 1];
                float p = span > 0 ? (frame - t.f[k - 1]) / span : 1f;
                return Mathf.Lerp(t.v[(k - 1) * stride + channel], t.v[k * stride + channel], p);
            }
            return t.v[(t.f.Length - 1) * stride + channel];
        }

        // giá trị bậc thang của track (không nội suy)
        static float SampleStep(TimelineTrackDef t, float frame)
        {
            int k = 0;
            while (k + 1 < t.f.Length && t.f[k + 1] <= frame) k++;
            return t.v[k];
        }

        // trả node về vị trí gốc
        void ResetNodes()
        {
            foreach (LayoutNodeItem item in _items) item.ResetTransform();
        }

        // tạo sprite từ texture UI, kèm viền 9-slice nếu có
        Sprite SpriteOf(LayoutNodeDef n)
        {
            Texture2D tex = _catalog.GetUiTexture(n.sprite);
            if (!tex) return null;
            float k = _catalog.TextureScale(tex);
            Vector4 border = n.s9 != 0 ? new Vector4(Mathf.Clamp(n.cl * k, 0, tex.width * 0.5f), Mathf.Clamp(n.cb9 * k, 0, tex.height * 0.5f), Mathf.Clamp(n.cr * k, 0, tex.width * 0.5f), Mathf.Clamp(n.ct * k, 0, tex.height * 0.5f)) : Vector4.zero;
            string key = n.sprite + "|" + border;
            if (_sprites.TryGetValue(key, out Sprite sprite)) return sprite;
            // HD texture: twice the pixels per unit keeps the original on-screen size
            sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f * k, 0, SpriteMeshType.FullRect, border);
            sprite.name = n.sprite;
            _sprites[key] = sprite;
            return sprite;
        }

        // material chữ có viền và bóng theo node, dùng chung cho các node giống nhau
        Material FontMaterialOf(LayoutNodeDef n)
        {
            if (!_gameFont || (n.ols <= 0 && n.shx == 0 && n.shy == 0)) return null;
            long key = ((long)n.olr << 56) | ((long)n.olg << 48) | ((long)n.olb << 40) | ((long)n.ola << 32) | ((long)Mathf.RoundToInt(n.ols * 4) << 24) | ((long)(n.shx != 0 || n.shy != 0 ? 1 : 0) << 16) | ((long)(n.sha & 255) << 8) | (long)(Mathf.RoundToInt(n.shx + n.shy * 16) & 255);
            if (_fontMats.TryGetValue(key, out Material mat)) return mat;
            mat = new Material(_gameFont.material) { name = "LayoutFont" + _fontMats.Count };
            if (n.ols > 0)
            {
                mat.EnableKeyword("OUTLINE_ON");
                mat.SetFloat(OutlineWidth, Mathf.Min(0.12f * n.ols, 0.35f));
                mat.SetColor(OutlineColor, new Color32((byte)n.olr, (byte)n.olg, (byte)n.olb, (byte)n.ola));
            }
            if (n.shx != 0 || n.shy != 0)
            {
                mat.EnableKeyword("UNDERLAY_ON");
                mat.SetColor(UnderlayColor, new Color32((byte)n.shr, (byte)n.shg, (byte)n.shb, (byte)n.sha));
                mat.SetFloat(UnderlayOffsetX, Mathf.Clamp(n.shx * 0.25f, -1f, 1f));
                mat.SetFloat(UnderlayOffsetY, Mathf.Clamp(n.shy * 0.25f, -1f, 1f));
            }
            _fontMats[key] = mat;
            return mat;
        }

        // huỷ sprite và material chữ tạo lúc chạy
        void OnDestroy()
        {
            foreach (Sprite s in _sprites.Values) Destroy(s);
            foreach (Material m in _fontMats.Values) Destroy(m);
        }
    }
}
