using System;
using UnityEngine;
using Vtcong.Extensions;

namespace DragonBall
{
    // nền, khung nằm trong SafeAreaFitter nhưng vẫn phủ ra tới mép màn hình, không để hở ở cạnh tai thỏ
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public class SafeAreaBleed : MonoBehaviour
    {
        [Tooltip("Các cạnh được kéo ra tới mép màn hình")]
        [SerializeField] private SafeEdges _edges = SafeEdges.Left | SafeEdges.Right;
        [Tooltip("Bật khi trong nền có nút, chữ: chỉ nền được kéo ra, con giữ nguyên chỗ trong vùng an toàn")]
        [SerializeField] private bool _keepChildren;
        [SerializeField, HideInInspector] private RectTransform _rect;
        [SerializeField, HideInInspector] private SafeAreaFitter _fitter;

        [NonSerialized] private RectTransform _safe;
        [NonSerialized] private RectTransform _screen;
        [NonSerialized] private Vector2 _extraMin; // phần đang kéo thêm về trái, dưới
        [NonSerialized] private Vector2 _extraMax; // phần đang kéo thêm về phải, trên

#if UNITY_EDITOR
        // tự gán tham chiếu còn thiếu
        private void OnValidate()
        {
            if (!_rect) _rect = transform as RectTransform;
            if (!_fitter) _fitter = GetComponentInParent<SafeAreaFitter>(true);
        }
#endif

        // theo dõi trước mỗi lần Canvas vẽ
        private void OnEnable()
        {
            if (!_fitter)
            {
                Debug.LogWarning($"SafeAreaBleed: {name} không nằm trong SafeAreaFitter", this);
                return;
            }

            _safe = (RectTransform)_fitter.transform;
            _screen = (RectTransform)_safe.parent;
            Canvas.preWillRenderCanvases += Refresh;
            Refresh();
        }

        // ngừng theo dõi
        private void OnDisable() => Canvas.preWillRenderCanvases -= Refresh;

        // kéo nền ra đúng bằng lề an toàn, chỉ ghi khi lề đổi
        private void Refresh()
        {
            var size = _screen.rect.size;
            var insetMin = _safe.anchorMin * size;
            var insetMax = (Vector2.one - _safe.anchorMax) * size;
            var extraMin = new Vector2(Pick(SafeEdges.Left, insetMin.x), Pick(SafeEdges.Bottom, insetMin.y));
            var extraMax = new Vector2(Pick(SafeEdges.Right, insetMax.x), Pick(SafeEdges.Top, insetMax.y));
            if (extraMin == _extraMin && extraMax == _extraMax) return;

            var growMin = extraMin - _extraMin;
            var growMax = extraMax - _extraMax;
            _rect.offsetMin -= growMin;
            _rect.offsetMax += growMax;
            if (_keepChildren) HoldChildren(growMin, growMax);
            _extraMin = extraMin;
            _extraMax = extraMax;
        }

        // bù lại phần nền vừa nới để các con không trôi theo
        private void HoldChildren(Vector2 growMin, Vector2 growMax)
        {
            var grow = growMin + growMax;
            for (int i = 0; i < _rect.childCount; i++)
            {
                if (_rect.GetChild(i) is not RectTransform child) continue;
                child.offsetMin += growMin - child.anchorMin * grow;
                child.offsetMax += growMin - child.anchorMax * grow;
            }
        }

        // lề của một cạnh, bằng 0 nếu cạnh đó không cần kéo
        private float Pick(SafeEdges edge, float inset) => (_edges & edge) != 0 ? inset : 0f;
    }
}
