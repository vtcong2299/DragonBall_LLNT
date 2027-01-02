using Sirenix.OdinInspector;
using UnityEngine;
using Vtcong.Core;

namespace DragonBall
{
    // map chiến đấu: ảnh nền, vị trí đứng của team/địch, tự căn theo kích cỡ màn hình
    public class MapManager : CustomBehaviour, IUpdateBehaviour
    {
        public const int TeamSlotCount = 4;
        public const int EnemySlotCount = 5;

        [SerializeField] private Camera _camera;
        [SerializeField] private SpriteRenderer _background;
        [SerializeField] private Vector2 _designSize = new Vector2(17.78f, 10f); // khung thiết kế (world) = 1280x720 ở 72 px/unit
        [SerializeField] private Transform _teamGroup;
        [SerializeField] private Transform _enemyGroup;
        [SerializeField] private Transform[] _teamSlots = new Transform[TeamSlotCount]; // 0,1 hàng trên; 2,3 hàng dưới
        [SerializeField] private Transform[] _enemySlots = new Transform[EnemySlotCount]; // quái nhỏ: 0,1,2 hàng trước (trên-giữa-dưới); 3,4 hàng sau (trên, dưới)
        [SerializeField] private Transform _bossSlot;

        private int _lastWidth;
        private int _lastHeight;
        private Rect _lastSafeArea;

        public Transform BossSlot => _bossSlot;

#if UNITY_EDITOR
        // tự gán tham chiếu còn thiếu trong các con
        private void OnValidate()
        {
            if (!_background)
            {
                var bg = transform.Find("Background");
                if (bg) bg.TryGetComponent(out _background);
            }

            if (!_teamGroup) _teamGroup = transform.Find("TeamSlots");
            if (!_enemyGroup) _enemyGroup = transform.Find("EnemySlots");

            if (_teamSlots == null || _teamSlots.Length != TeamSlotCount) _teamSlots = new Transform[TeamSlotCount];
            for (int i = 0; i < TeamSlotCount; i++)
            {
                if (!_teamSlots[i]) _teamSlots[i] = transform.Find("TeamSlots/SlotTeam" + i);
            }

            if (_enemySlots == null || _enemySlots.Length != EnemySlotCount) _enemySlots = new Transform[EnemySlotCount];
            for (int i = 0; i < EnemySlotCount; i++)
            {
                if (!_enemySlots[i]) _enemySlots[i] = transform.Find("EnemySlots/SlotEnemy" + i);
            }

            if (!_bossSlot) _bossSlot = transform.Find("EnemySlots/SlotBoss");
        }

        // vẽ khung thiết kế và vị trí slot team, enemy, boss trong Scene view
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(transform.position, _designSize);
            DrawSlots(_teamSlots, Color.cyan, "Team ", 0.4f);
            DrawSlots(_enemySlots, Color.red, "Enemy ", 0.4f);
            if (!_bossSlot) return;
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(_bossSlot.position, 0.6f);
            UnityEditor.Handles.Label(_bossSlot.position + Vector3.up * 0.8f, "Boss");
        }

        // vẽ vòng và nhãn cho một nhóm slot
        private static void DrawSlots(Transform[] slots, Color color, string label, float radius)
        {
            if (slots == null) return;
            Gizmos.color = color;
            for (int i = 0; i < slots.Length; i++)
            {
                if (!slots[i]) continue;
                Gizmos.DrawWireSphere(slots[i].position, radius);
                UnityEditor.Handles.Label(slots[i].position + Vector3.up * (radius + 0.2f), label + i);
            }
        }
#endif

        // khởi tạo 1 lần, GameController gọi
        public void StartClass() => ApplyLayout();

        // căn lại khi màn hình đổi kích cỡ hoặc safe area (xoay máy, đổi cửa sổ)
        public void OnBehaviourUpdate(float dt)
        {
            if (Screen.width == _lastWidth && Screen.height == _lastHeight && Screen.safeArea == _lastSafeArea) return;
            ApplyLayout();
        }

        // đổi ảnh nền map rồi căn lại cho phủ kín màn hình
        public void SetMap(Sprite sprite)
        {
            if (!sprite)
            {
                Debug.LogWarning("MapManager: sprite map bị null");
                return;
            }

            _background.sprite = sprite;
            ApplyLayout();
        }

        // lấy vị trí đứng của slot team theo index
        public Transform GetTeamSlot(int index)
        {
            if (index < 0 || index >= _teamSlots.Length)
            {
                Debug.LogError("MapManager: slot team không tồn tại: " + index);
                return null;
            }

            return _teamSlots[index];
        }

        // lấy vị trí đứng của slot quái nhỏ theo index
        public Transform GetEnemySlot(int index)
        {
            if (index < 0 || index >= _enemySlots.Length)
            {
                Debug.LogError("MapManager: slot enemy không tồn tại: " + index);
                return null;
            }

            return _enemySlots[index];
        }

        // căn camera, ảnh nền và 2 nhóm slot theo màn hình hiện tại
        [Button]
        private void ApplyLayout()
        {
            if (!_camera)
            {
                Debug.LogWarning("MapManager: thiếu Camera");
                return;
            }

            _lastWidth = Screen.width;
            _lastHeight = Screen.height;
            _lastSafeArea = Screen.safeArea;

            // màn hẹp (tablet) thì nới chiều cao để luôn thấy đủ bề ngang khung thiết kế
            float aspect = _camera.aspect;
            float designHalfW = _designSize.x * 0.5f;
            _camera.orthographicSize = Mathf.Max(_designSize.y * 0.5f, designHalfW / aspect);

            float viewH = _camera.orthographicSize * 2f;
            float viewW = viewH * aspect;
            FitBackground(viewW, viewH);

            // màn rộng (điện thoại dài) thì đẩy 2 phe ra 2 mép, chừa phần tai thỏ
            float pxToWorld = _lastWidth > 0 ? viewW / _lastWidth : 0f;
            float safeLeft = _lastSafeArea.xMin * pxToWorld;
            float safeRight = (_lastWidth - _lastSafeArea.xMax) * pxToWorld;
            float viewHalfW = viewW * 0.5f;
            if (_teamGroup) _teamGroup.localPosition = new Vector3(designHalfW - viewHalfW + safeLeft, 0f, 0f);
            if (_enemyGroup) _enemyGroup.localPosition = new Vector3(viewHalfW - safeRight - designHalfW, 0f, 0f);
        }

        // phóng ảnh nền vừa phủ kín khung nhìn
        private void FitBackground(float viewW, float viewH)
        {
            if (!_background || !_background.sprite)
            {
                Debug.LogWarning("MapManager: thiếu Background hoặc sprite map");
                return;
            }

            Vector3 size = _background.sprite.bounds.size;
            float scale = Mathf.Max(viewW / size.x, viewH / size.y);
            _background.transform.localScale = new Vector3(scale, scale, 1f);
        }
    }
}
