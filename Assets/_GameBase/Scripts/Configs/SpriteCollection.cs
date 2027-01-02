using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace DragonBall
{
    // sprite đổi trong lúc chạy, lấy qua GameManager.Instance.spriteCollection
    [CreateAssetMenu(fileName = "SpriteCollection", menuName = "DragonBall/Sprite Collection")]
    public class SpriteCollection : SerializedScriptableObject
    {
        [Title("Map")]
        [DictionaryDrawerSettings(KeyLabel = "Map", ValueLabel = "Sprite")]
        [SerializeField] private Dictionary<EnumCollection.MapType, Sprite> _maps = new Dictionary<EnumCollection.MapType, Sprite>(); // map_capsule_house -> CapsuleHouse

        // lấy ảnh nền map theo loại map
        public Sprite GetMap(EnumCollection.MapType type) => Get(_maps, type);

        // tra dictionary, báo lỗi khi thiếu key hoặc sprite
        private static Sprite Get<TKey>(Dictionary<TKey, Sprite> dict, TKey key)
        {
            if (dict.TryGetValue(key, out var sprite) && sprite) return sprite;

            Debug.LogError("SpriteCollection: thiếu sprite " + key);
            return null;
        }

        #region Tool

#if UNITY_EDITOR
        private const string MapFolder = "Assets/_GameBase/Sprites/Maps";
        private const string MapPrefix = "map_";

        // nạp mọi sprite map_<tên enum dạng snake_case> trong folder Maps, vd map_capsule_house
        [Button]
        private void LoadMaps()
        {
            UnityEditor.Undo.RecordObject(this, "Load Maps");
            if (_maps == null) _maps = new Dictionary<EnumCollection.MapType, Sprite>();
            foreach (string guid in UnityEditor.AssetDatabase.FindAssets("t:Sprite", new[] { MapFolder }))
            {
                string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                var sprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(path);
                string fileName = System.IO.Path.GetFileNameWithoutExtension(path);
                string enumName = fileName.StartsWith(MapPrefix) ? fileName.Substring(MapPrefix.Length).Replace("_", "") : null;
                if (!System.Enum.TryParse(enumName, true, out EnumCollection.MapType type) || !System.Enum.IsDefined(typeof(EnumCollection.MapType), type))
                {
                    Debug.LogWarning("SpriteCollection: tên map không khớp EnumCollection.MapType: " + path);
                    continue;
                }

                _maps[type] = sprite;
            }

            UnityEditor.EditorUtility.SetDirty(this);
        }
#endif

        #endregion
    }
}
