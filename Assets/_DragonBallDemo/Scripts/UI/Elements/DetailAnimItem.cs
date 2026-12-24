using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DragonBallDemo
{
    public class DetailAnimItem : MonoBehaviour
    {
        static readonly Color ColorNormal = new(0.16f, 0.18f, 0.23f, 1f);
        static readonly Color ColorSelected = new(0.24f, 0.43f, 0.95f, 1f);
        static readonly Color ColorSkill = new(0.35f, 0.24f, 0.08f, 1f);
        static readonly Color ColorSkillSelected = new(0.93f, 0.6f, 0.12f, 1f);

        [SerializeField] private Image _imgBg;
        [SerializeField] private TMP_Text _txtName;
        [SerializeField] private RectTransform _rect;

        string _animName;
        bool _skill;
        Action<string> _onClick;

        public RectTransform Rect => _rect;
        public string AnimName => _animName;
        public bool IsSkill => _skill;

        // gán nhãn và khoá cho nút animation hoặc nút skill
        public void SetInfo(string label, string key, Action<string> onClick, bool skill = false)
        {
            _animName = key;
            _skill = skill;
            _onClick = onClick;
            _txtName.SetText(label);
            SetSelected(false);
        }

        // tô màu nút đang phát
        public void SetSelected(bool selected) => _imgBg.color = _skill ? selected ? ColorSkillSelected : ColorSkill : selected ? ColorSelected : ColorNormal;

        // phát animation của nút
        public void OnClickAnim() => _onClick?.Invoke(_animName);

#if UNITY_EDITOR
        // tự gán tham chiếu theo tên con
        void OnValidate()
        {
            if (!_rect) _rect = (RectTransform)transform;
            if (!_imgBg) TryGetComponent(out _imgBg);
            if (_txtName) return;
            Transform child = transform.Find("TxtName");
            if (child) child.TryGetComponent(out _txtName);
        }
#endif
    }
}
