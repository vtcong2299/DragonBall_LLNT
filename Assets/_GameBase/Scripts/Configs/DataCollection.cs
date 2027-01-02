using Sirenix.OdinInspector;
using UnityEngine;

namespace DragonBall
{
    // config game (chỉ đọc khi chạy), lấy qua GameManager.Instance.dataCollection
    // có config nào thì thêm field vào đây; Odin lưu được cả Dictionary, class lồng nhau, interface
    [CreateAssetMenu(fileName = "DataCollection", menuName = "DragonBall/Data Collection")]
    public class DataCollection : SerializedScriptableObject
    {
    }
}
