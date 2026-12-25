using UnityEngine;
using Vtcong.Core;

namespace DragonBall
{
    // sống xuyên scene: data, config, profile đặt ở đây
    [Singleton("GameManager", true)]
    public class GameManager : SerializedSingleton<GameManager>
    {
        public override void Init()
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 60;
        }
    }
}
