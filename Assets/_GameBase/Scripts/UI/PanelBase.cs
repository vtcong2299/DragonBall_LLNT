using Vtcong.Core;

namespace DragonBall
{
    // lớp cha của mọi panel
    public abstract class PanelBase : BaseUI
    {
        // khởi tạo 1 lần, UIManager gọi
        public virtual void StartClass()
        {
        }
    }
}
