using UnityEngine;

namespace DragonBallDemo
{
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private PanelDetail _panelDetail;
        [SerializeField] private PanelBrowser _panelBrowser;

        public PanelBrowser PanelBrowser => _panelBrowser;
        public PanelDetail PanelDetail => _panelDetail;

        public void StartClass()
        {
            _panelDetail.StartClass();
            _panelBrowser.StartClass();
        }
    }
}
