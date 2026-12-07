using System.Windows.Forms;

namespace Msp2AssetScraper2._0.Forms
{
    public partial class BlurFrm : Form
    {
        public BlurFrm(Form parentFrm, Form mainFrm)
        {
            CheckForIllegalCrossThreadCalls = false;
            InitializeComponent();

            Size = parentFrm.Size;
            Location = parentFrm.Location;

            Show(parentFrm);

            mainFrm.Owner = this;
            mainFrm.ShowDialog();
            Dispose();
        }
    }
}
