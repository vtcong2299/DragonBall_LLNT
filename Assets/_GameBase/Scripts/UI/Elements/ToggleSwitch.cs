using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DragonBall
{
    // Nút gạt Mở/Tắt: đổi cả hình nền lẫn chữ theo trạng thái
    public class ToggleSwitch : MonoBehaviour
    {
        [SerializeField] private Image _imgBackground;
        [SerializeField] private TMP_Text _txtOn;
        [SerializeField] private TMP_Text _txtOff;
        [SerializeField] private Sprite _spriteOn;
        [SerializeField] private Sprite _spriteOff;
        [SerializeField] private bool _isOn = true;

        public bool IsOn => _isOn;

        // đặt trạng thái và hiển thị lại
        public void SetInfo(bool isOn)
        {
            _isOn = isOn;
            _imgBackground.sprite = isOn ? _spriteOn : _spriteOff;
            _txtOn.gameObject.SetActive(isOn);
            _txtOff.gameObject.SetActive(!isOn);
        }

        // đảo trạng thái, gán vào onClick trên prefab
        public void OnClickToggle() => SetInfo(!_isOn);

#if UNITY_EDITOR
        // tự gán tham chiếu còn thiếu
        void OnValidate()
        {
            if (!_imgBackground) TryGetComponent(out _imgBackground);
            if (!_txtOn && transform.Find("TxtOn")) _txtOn = transform.Find("TxtOn").GetComponent<TMP_Text>();
            if (!_txtOff && transform.Find("TxtOff")) _txtOff = transform.Find("TxtOff").GetComponent<TMP_Text>();
        }
#endif
    }
}
