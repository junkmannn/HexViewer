using System.Windows.Forms;

namespace HexViewerNS
{

internal class VScrollBar2 : VScrollBar
{
    public VScrollBar2() : base() { }

    protected override void OnMouseWheel(MouseEventArgs _e)
    {
        // Ignore mouse wheel event
    }
}

}
