using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DragonBallDemo
{
    public class BrowserTileItem : MonoBehaviour
    {
        static readonly Color ColorNormal = new(0.11f, 0.12f, 0.15f, 1f);
        static readonly Color ColorSelected = new(0.24f, 0.43f, 0.95f, 1f);

        [SerializeField] private Image _imgBg;
        [SerializeField] private RawImage _icon;
        [SerializeField] private Image _imgStar;
        [SerializeField] private TMP_Text _txtName;
        [SerializeField] private TMP_Text _txtSub;
        [SerializeField] private RectTransform _rect;

        int _index;
        Action<int> _onClick;

        public RectTransform Rect => _rect;

        // hiển thị một ô theo dữ liệu truyền vào
        public void SetInfo(int index, Texture icon, string title, string sub, Color starColor, Action<int> onClick)
        {
            _index = index;
            _onClick = onClick;
            _icon.texture = icon;
            _icon.enabled = icon;
            if (icon) FitIcon(icon);
            _txtName.SetText(title);
            _txtSub.SetText(sub);
            _imgStar.color = starColor;
            SetSelected(false);
        }

        // đổi màu nền khi được chọn
        public void SetSelected(bool selected) => _imgBg.color = selected ? ColorSelected : ColorNormal;

        // báo cho panel biết ô này được bấm
        public void OnClickTile() => _onClick?.Invoke(_index);

        // giữ đúng tỉ lệ ảnh trong khung icon
        void FitIcon(Texture icon)
        {
            RectTransform rt = _icon.rectTransform;
            Vector2 box = ((RectTransform)rt.parent).rect.size;
            float scale = Mathf.Min(box.x / icon.width, box.y / icon.height, 1.5f);
            rt.sizeDelta = new Vector2(icon.width * scale, icon.height * scale);
        }

#if UNITY_EDITOR
        // tự gán tham chiếu theo tên con
        void OnValidate()
        {
            if (!_rect) _rect = (RectTransform)transform;
            if (!_imgBg) TryGetComponent(out _imgBg);
            if (!_icon) FindChild("Pic/IconTile", out _icon);
            if (!_imgStar) FindChild("ImgStar", out _imgStar);
            if (!_txtName) FindChild("TxtName", out _txtName);
            if (!_txtSub) FindChild("TxtSub", out _txtSub);
        }

        // tìm component trên object con theo đường dẫn
        void FindChild<T>(string path, out T component) where T : Component
        {
            component = null;
            Transform child = transform.Find(path);
            if (child) child.TryGetComponent(out component);
        }
#endif
    }
}
