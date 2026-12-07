namespace Msp2AssetScraper2._0.Forms.Controls
{
    partial class ItemControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ItemControl));
            this.itemPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.closeBtn = new Guna.UI2.WinForms.Guna2CircleButton();
            this.sprite = new System.Windows.Forms.PictureBox();
            this.menuStrip = new Guna.UI2.WinForms.Guna2ContextMenuStrip();
            this.detailMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.copyImgMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.GunaMsg = new Guna.UI2.WinForms.Guna2MessageDialog();
            this.itemPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sprite)).BeginInit();
            this.menuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // itemPanel
            // 
            this.itemPanel.BackColor = System.Drawing.Color.Transparent;
            this.itemPanel.BorderColor = System.Drawing.Color.Transparent;
            this.itemPanel.BorderRadius = 6;
            this.itemPanel.BorderThickness = 4;
            this.itemPanel.Controls.Add(this.closeBtn);
            this.itemPanel.Controls.Add(this.sprite);
            resources.ApplyResources(this.itemPanel, "itemPanel");
            this.itemPanel.Name = "itemPanel";
            this.itemPanel.UseTransparentBackground = true;
            // 
            // closeBtn
            // 
            this.closeBtn.Animated = true;
            this.closeBtn.BorderColor = System.Drawing.Color.Empty;
            this.closeBtn.BorderThickness = 3;
            this.closeBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.closeBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.closeBtn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.closeBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.closeBtn.FillColor = System.Drawing.Color.Empty;
            resources.ApplyResources(this.closeBtn, "closeBtn");
            this.closeBtn.ForeColor = System.Drawing.Color.White;
            this.closeBtn.Image = ((System.Drawing.Image)(resources.GetObject("closeBtn.Image")));
            this.closeBtn.Name = "closeBtn";
            this.closeBtn.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.closeBtn.UseTransparentBackground = true;
            this.closeBtn.Click += new System.EventHandler(this.closeBtn_Click);
            // 
            // sprite
            // 
            this.sprite.ContextMenuStrip = this.menuStrip;
            resources.ApplyResources(this.sprite, "sprite");
            this.sprite.Name = "sprite";
            this.sprite.TabStop = false;
            this.sprite.Click += new System.EventHandler(this.sprite_Click);
            // 
            // menuStrip
            // 
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.copyImgMenu,
            this.detailMenu});
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.RenderStyle.ArrowColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.menuStrip.RenderStyle.BorderColor = System.Drawing.Color.Gainsboro;
            this.menuStrip.RenderStyle.ColorTable = null;
            this.menuStrip.RenderStyle.RoundedEdges = true;
            this.menuStrip.RenderStyle.SelectionArrowColor = System.Drawing.Color.White;
            this.menuStrip.RenderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.menuStrip.RenderStyle.SelectionForeColor = System.Drawing.Color.White;
            this.menuStrip.RenderStyle.SeparatorColor = System.Drawing.Color.Gainsboro;
            this.menuStrip.RenderStyle.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            resources.ApplyResources(this.menuStrip, "menuStrip");
            this.menuStrip.Opening += new System.ComponentModel.CancelEventHandler(this.menuStrip_Opening);
            // 
            // detailMenu
            // 
            this.detailMenu.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.detailMenu.Name = "detailMenu";
            resources.ApplyResources(this.detailMenu, "detailMenu");
            this.detailMenu.Click += new System.EventHandler(this.detailMenu_Click);
            // 
            // copyImgMenu
            // 
            this.copyImgMenu.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.copyImgMenu.Name = "copyImgMenu";
            resources.ApplyResources(this.copyImgMenu, "copyImgMenu");
            this.copyImgMenu.Click += new System.EventHandler(this.copyImgMenu_Click);
            // 
            // GunaMsg
            // 
            this.GunaMsg.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;
            this.GunaMsg.Caption = null;
            this.GunaMsg.Icon = Guna.UI2.WinForms.MessageDialogIcon.Information;
            this.GunaMsg.Parent = null;
            this.GunaMsg.Style = Guna.UI2.WinForms.MessageDialogStyle.Dark;
            this.GunaMsg.Text = null;
            // 
            // ItemControl
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.Controls.Add(this.itemPanel);
            this.DoubleBuffered = true;
            this.Name = "ItemControl";
            this.itemPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.sprite)).EndInit();
            this.menuStrip.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel itemPanel;
        private System.Windows.Forms.PictureBox sprite;
        private Guna.UI2.WinForms.Guna2CircleButton closeBtn;
        private Guna.UI2.WinForms.Guna2ContextMenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem detailMenu;
        private System.Windows.Forms.ToolStripMenuItem copyImgMenu;
        private Guna.UI2.WinForms.Guna2MessageDialog GunaMsg;
    }
}
