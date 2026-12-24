using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DragonBallDemo
{
    public class LayoutNodeItem : MonoBehaviour
    {
        [SerializeField] private RectTransform _rect;
        [SerializeField] private Image _img;
        [SerializeField] private TMP_Text _txtLabel;
        [SerializeField] private RectMask2D _mask;

        Vector2 _basePos;
        Vector2 _baseScale;
        float _baseRot;
        float _baseAlpha;
        Color _imgColor;
        TMP_FontAsset _defaultFont;
        Material _defaultFontMat;

        public RectTransform Rect => _rect;
        public Vector2 BasePos => _basePos;
        public Vector2 BaseScale => _baseScale;
        public float BaseRot => _baseRot;

        // dựng một node layout Cocos thành RectTransform uGUI
        public void SetInfo(LayoutNodeDef n, Sprite sprite, TMP_FontAsset font, Material fontMat)
        {
            if (!_defaultFont)
            {
                _defaultFont = _txtLabel.font;
                _defaultFontMat = _txtLabel.fontSharedMaterial;
            }
            _txtLabel.font = font ? font : _defaultFont;
            _txtLabel.fontSharedMaterial = fontMat ? fontMat : font ? font.material : _defaultFontMat;
            gameObject.name = string.IsNullOrEmpty(n.key) ? n.type : n.key;
            _rect.anchorMin = Vector2.zero;
            _rect.anchorMax = Vector2.zero;
            _rect.pivot = new Vector2(n.px, n.py);
            _basePos = new Vector2(n.x, n.y);
            _baseScale = new Vector2(n.sx, n.sy);
            _baseRot = n.rot;
            _rect.sizeDelta = new Vector2(n.w, n.h);
            _baseAlpha = n.alpha / 255f;
            _mask.enabled = n.clip != 0;
            SetGraphic(n, sprite);
            SetLabel(n);
            ApplyTransform(_basePos, _baseScale, _baseRot, 1f);
            gameObject.SetActive(n.visible != 0);
        }

        // áp vị trí, co giãn, góc xoay và độ mờ (từ timeline hoặc gốc)
        public void ApplyTransform(Vector2 pos, Vector2 scale, float rot, float alpha)
        {
            _rect.anchoredPosition = pos;
            _rect.localScale = new Vector3(scale.x, scale.y, 1f);
            _rect.localEulerAngles = new Vector3(0f, 0f, -rot);
            Color c = _imgColor;
            c.a *= alpha;
            _img.color = c;
            _txtLabel.alpha = _baseAlpha * alpha;
        }

        // trả node về trạng thái gốc trước khi chạy timeline
        public void ResetTransform() => ApplyTransform(_basePos, _baseScale, _baseRot, 1f);

        // ảnh nền: sprite (có 9-slice), màu nền panel hoặc thanh tiến độ
        void SetGraphic(LayoutNodeDef n, Sprite sprite)
        {
            var tint = new Color(n.r / 255f, n.g / 255f, n.b / 255f, 1f);
            _img.sprite = sprite;
            _img.type = sprite && n.type == "LoadingBar" ? Image.Type.Filled : sprite && n.s9 != 0 && sprite.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple;
            _img.fillMethod = Image.FillMethod.Horizontal;
            _img.fillOrigin = n.bdir == 1 ? 1 : 0;
            _img.fillAmount = n.type == "LoadingBar" ? Mathf.Clamp01(n.pct / 100f) : 1f;
            bool solid = !sprite && (n.type == "Panel" || n.type == "ListView") && n.bgType == 1;
            _img.enabled = sprite || solid;
            _imgColor = solid ? new Color(n.bgr / 255f, n.bgg / 255f, n.bgb / 255f, n.bga / 255f * _baseAlpha) : new Color(tint.r, tint.g, tint.b, _baseAlpha);
        }

        // chữ của Text, TextBMFont, TextField, tiêu đề Button
        void SetLabel(LayoutNodeDef n)
        {
            string text = !string.IsNullOrEmpty(n.text) ? n.text : n.type == "TextField" ? n.ph : null;
            bool show = !string.IsNullOrEmpty(text) && (n.type == "Text" || n.type == "TextBMFont" || n.type == "TextField" || n.type == "Button");
            _txtLabel.enabled = show;
            if (!show) return;
            _txtLabel.SetText(text);
            _txtLabel.fontSize = n.fontSize > 0 ? n.fontSize : Mathf.Max(14f, n.h * 0.7f);
            _txtLabel.color = n.type == "Button" ? new Color(n.tr / 255f, n.tg / 255f, n.tb / 255f, _baseAlpha) : new Color(n.r / 255f, n.g / 255f, n.b / 255f, _baseAlpha);
            _txtLabel.alignment = Align(n.type == "Button" || n.type == "TextBMFont" ? 1 : n.ha, n.type == "Button" || n.type == "TextBMFont" ? 1 : n.va);
            _txtLabel.textWrappingMode = n.w > 0 && n.type == "Text" ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;
        }

        // căn chữ theo ha (0 trái, 1 giữa, 2 phải) và va (0 trên, 1 giữa, 2 dưới)
        static TextAlignmentOptions Align(int ha, int va)
        {
            if (va == 0) return ha == 1 ? TextAlignmentOptions.Top : ha == 2 ? TextAlignmentOptions.TopRight : TextAlignmentOptions.TopLeft;
            if (va == 2) return ha == 1 ? TextAlignmentOptions.Bottom : ha == 2 ? TextAlignmentOptions.BottomRight : TextAlignmentOptions.BottomLeft;
            return ha == 1 ? TextAlignmentOptions.Center : ha == 2 ? TextAlignmentOptions.Right : TextAlignmentOptions.Left;
        }

#if UNITY_EDITOR
        // tự gán tham chiếu theo tên con
        void OnValidate()
        {
            if (!_rect) _rect = (RectTransform)transform;
            if (!_img) TryGetComponent(out _img);
            if (!_mask) TryGetComponent(out _mask);
            if (_txtLabel) return;
            Transform child = transform.Find("TxtLabel");
            if (child) child.TryGetComponent(out _txtLabel);
        }
#endif
    }
}
