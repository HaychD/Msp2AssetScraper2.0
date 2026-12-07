using System.Windows.Forms;

namespace Msp2AssetScraper2._0.Forms.Controls
{
    public class InvenFlowPanel : FlowLayoutPanel
    {

        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                cp.ExStyle |= 0x2000000 | 0x02000000;
                return cp;
            }
        }

        public InvenFlowPanel()
            => DoubleBuffered = true;

        protected override void OnScroll(ScrollEventArgs se)
        {
            Invalidate();
            base.OnScroll(se);
        }

    }
}
