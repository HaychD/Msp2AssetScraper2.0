using System;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Msp2AssetScraper2._0.Forms.Controls
{
    public partial class ItemControl : UserControl
    {

        public string ItemName { get; set; }
        public int ItemId { get; set; }
        public string ItemColors { get; set; }
        public string ItemAsset { get; set; }
        public Image ItemSprite { get { return sprite.Image; } set { sprite.Image = value; } }
        public bool Selected { get { return closeBtn.Visible; } set { if (value == true)
                {
                    itemPanel.BorderColor = BorderClrs[0];
                    closeBtn.FillColor = BorderClrs[0];
                    closeBtn.BorderColor = BorderClrs[1];
                    closeBtn.Visible = true;
                    return;
                }

                itemPanel.BorderColor = Color.Transparent;
                closeBtn.FillColor = Color.Transparent;
                closeBtn.BorderColor = Color.Transparent;
                closeBtn.Visible = false;
            } }
        public Form BaseForm { private get { return GunaMsg.Parent; } set { GunaMsg.Parent = value; } }

        //private readonly Color[] BorderClrs = new Color[] { Color.FromArgb(97, 215, 232), Color.FromArgb(220, 0, 123), Color.FromArgb(86, 192, 214), Color.FromArgb(203, 0, 114) };
        private readonly Color[] BorderClrs = new Color[] { Color.FromArgb(97, 215, 232), Color.FromArgb(86, 192, 214) };

        public ItemControl(Form baseForm = null, string itemName = null, int itemId = 0, string itemClrs = null, string itemAsset = null, Image itemSprite = null, bool itemSelected = false)
        {
            CheckForIllegalCrossThreadCalls = false;
            InitializeComponent();

            BaseForm = baseForm;
            ItemName = itemName;
            ItemId = itemId;
            ItemColors = itemClrs;
            ItemAsset = itemAsset;
            ItemSprite = itemSprite;
            Selected = itemSelected;
        }

        private void closeBtn_Click(object sender, EventArgs e)
            => Selected = false;

        private void sprite_Click(object sender, EventArgs e)
        {
            if(!Selected)
                Selected = true;
        }

        private void detailMenu_Click(object sender, EventArgs e)
            => _ = new BlurFrm(BaseForm, new ItemInfoFrm(sprite.Image, ItemName, ItemAsset, ItemColors));

        private void menuStrip_Opening(object sender, System.ComponentModel.CancelEventArgs e)
            => e.Cancel = !Selected;

        private void copyImgMenu_Click(object sender, EventArgs e)
        {
            try
            {
                Clipboard.SetImage(sprite.Image);

                GunaMsg.Icon = MessageDialogIcon.Information;
                GunaMsg.Show("Successfully copied preview item :D", "Done!");
            }
            catch(Exception)
            {
                GunaMsg.Icon = MessageDialogIcon.Error;
                GunaMsg.Show("Something happened when attempting to copy the preview item image...", "Uh Oh!");
            }
        }
    }
}
