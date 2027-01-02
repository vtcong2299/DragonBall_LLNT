using System;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;
using Vtcong.Core;

namespace DragonBall
{
    public enum GameState : byte
    {
        Playing = 0,
        Paused = 1,
    }

    public static class TweenId
    {
        public const int GameState = 1;
    }

    public class GameController : Singleton<GameController>
    {
        public GameState state = GameState.Playing;

        public bool IsReady { get; private set; } // Start xong

        public MapManager mapManager;
        public UIManager uiManager;

        public override void Init()
        {
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (!mapManager) mapManager = FindAnyObjectByType<MapManager>();
            if (!uiManager) uiManager = FindAnyObjectByType<UIManager>();
        }
#endif

        private void Start()
        {
            mapManager.StartClass();
            uiManager.StartClass();
            IsReady = true;
        }

        #region GameState

        [Button]
        public void ChangeGameState(GameState newState)
        {
            state = newState;
            switch (state)
            {
                case GameState.Paused:
                    DOTween.Pause(TweenId.GameState);
                    break;
                case GameState.Playing:
                    DOTween.Play(TweenId.GameState);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(newState), newState, null);
            }
        }

        #endregion
    }
}
