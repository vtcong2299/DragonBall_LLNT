using UnityEngine;

namespace DragonBallDemo
{
    public class GameController : MonoBehaviour
    {
        [SerializeField] private DemoCatalogData _catalog;
        [SerializeField] private SpineView _spineView;
        [SerializeField] private SkillStage _skillStage;
        [SerializeField] private UIManager _uiManager;
        [SerializeField] private DemoAudio _audio;

        public UIManager UIManager => _uiManager;

        void Start()
        {
            _catalog.BuildLookup();
            _audio.StartClass();
            _spineView.StartClass();
            _skillStage.StartClass();
            _uiManager.StartClass();
        }
    }
}
