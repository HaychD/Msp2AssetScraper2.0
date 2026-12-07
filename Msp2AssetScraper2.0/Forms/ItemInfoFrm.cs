using System;
using System.Drawing;
using System.Windows.Forms;

namespace Msp2AssetScraper2._0.Forms
{
    public partial class ItemInfoFrm : Form
    {
        public Image ItemSprite { private get { return itemBox.Image; } set { itemBox.Image = value; } }

        public ItemInfoFrm(Image itemSprite = null, string itemName = null, string previewName = null, string clrCodes = null)
        {
            CheckForIllegalCrossThreadCalls = false;
            InitializeComponent();

            ItemSprite = itemSprite;
            iName.Text = itemName ?? "N/A";
            fName.Text = previewName ?? "N/A";
            dColors.Text = clrCodes is null ? "N/A" : (clrCodes == string.Empty ? "N/A" : clrCodes);

            if(TextRenderer.MeasureText(iName.Text, iName.Font).Width > Width - iName.Left - 20)
            {
                int maxWidth = Width - iName.Left - 20;
                string trimmedText = iName.Text;

                while(TextRenderer.MeasureText(trimmedText + "...", iName.Font).Width > maxWidth)
                    trimmedText = trimmedText.Substring(0, trimmedText.Length - 1);

                iName.Text = trimmedText + "...";
                toolTip.SetToolTip(iName, itemName);
            }

            if(TextRenderer.MeasureText(fName.Text, fName.Font).Width > Width - fName.Left - 20)
            {
                int maxWidth = Width - fName.Left - 20;
                string trimmedText = fName.Text;

                while(TextRenderer.MeasureText(trimmedText + "...", fName.Font).Width > maxWidth)
                    trimmedText = trimmedText.Substring(0, trimmedText.Length - 1);

                fName.Text = trimmedText + "...";
                toolTip.SetToolTip(fName, previewName);
            }

            if(TextRenderer.MeasureText(dColors.Text, dColors.Font).Width > Width - dColors.Left - 20)
            {
                int maxWidth = Width - dColors.Left - 20;
                string trimmedText = dColors.Text;

                while(TextRenderer.MeasureText(trimmedText + "...", dColors.Font).Width > maxWidth)
                    trimmedText = trimmedText.Substring(0, trimmedText.Length - 1);

                dColors.Text = trimmedText + "...";
                toolTip.SetToolTip(dColors, clrCodes);
            }
        }

        private void closeBtn_Click(object sender, EventArgs e)
            => Close();

        private void guna2CircleButton1_Click(object sender, EventArgs e)
            => itemBox.BackColor = Color.Black;

        private void guna2CircleButton2_Click(object sender, EventArgs e)
            => itemBox.BackColor = Color.FromArgb(235, 235, 235);

        private void guna2CircleButton3_Click(object sender, EventArgs e)
            => itemBox.BackColor = Color.Transparent;
    }
}
