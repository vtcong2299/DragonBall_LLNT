using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using Vtcong.Pool;

namespace DragonBall
{
    // prefab gameplay dùng pool, lấy qua GameManager.Instance.objectPool
    [CreateAssetMenu(fileName = "ObjectPool", menuName = "DragonBall/Object Pool")]
    public class ObjectPool : SerializedScriptableObject
    {
        #region Prefab chung

        [Title("Prefab chung")]
        [DictionaryDrawerSettings(KeyLabel = "Key", ValueLabel = "Prefab")]
        [SerializeField] private Dictionary<string, GameObject> _prefabs = new Dictionary<string, GameObject>();

        // lấy object từ pool tại vị trí, thiếu prefab trả null
        public GameObject InstantiatePrefab(string key, Vector3 position, Quaternion rotation, Transform parent = null)
        {
            var prefab = GetPrefab(key);
            return prefab ? VtcFastPool.GetPool(prefab, position, rotation, parent) : null;
        }

        // lấy object từ pool vào parent, thiếu prefab trả null
        public GameObject InstantiatePrefab(string key, Transform parent)
        {
            var prefab = GetPrefab(key);
            return prefab ? VtcFastPool.GetPool(prefab, parent) : null;
        }

        // trả object về pool
        public void DestroyPrefab(GameObject go)
        {
            if (!go) return;
            VtcFastPool.ReturnPool(go);
        }

        // tra prefab theo key, báo lỗi khi thiếu
        private GameObject GetPrefab(string key)
        {
            if (_prefabs.TryGetValue(key, out var prefab) && prefab) return prefab;

            Debug.LogError("ObjectPool: thiếu prefab " + key);
            return null;
        }

        #endregion
    }
}
