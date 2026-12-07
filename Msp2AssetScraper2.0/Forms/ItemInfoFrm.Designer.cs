namespace Msp2AssetScraper2._0.Forms
{
    partial class ItemInfoFrm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ItemInfoFrm));
            this.animater = new Guna.UI2.WinForms.Guna2AnimateWindow(this.components);
            this.alignPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.iName = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dColors = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.fName = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.guna2Separator1 = new Guna.UI2.WinForms.Guna2Separator();
            this.closeBtn = new Guna.UI2.WinForms.Guna2CircleButton();
            this.guna2CircleButton3 = new Guna.UI2.WinForms.Guna2CircleButton();
            this.guna2CircleButton2 = new Guna.UI2.WinForms.Guna2CircleButton();
            this.guna2CircleButton1 = new Guna.UI2.WinForms.Guna2CircleButton();
            this.itemBox = new System.Windows.Forms.PictureBox();
            this.toolTip = new Guna.UI2.WinForms.Guna2HtmlToolTip();
            this.alignPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.itemBox)).BeginInit();
            this.SuspendLayout();
            // 
            // animater
            // 
            this.animater.AnimationType = Guna.UI2.WinForms.Guna2AnimateWindow.AnimateWindowType.AW_BLEND;
            this.animater.TargetForm = this;
            // 
            // alignPanel
            // 
            this.alignPanel.BackColor = System.Drawing.Color.Transparent;
            this.alignPanel.BorderRadius = 5;
            this.alignPanel.Controls.Add(this.iName);
            this.alignPanel.Controls.Add(this.label4);
            this.alignPanel.Controls.Add(this.dColors);
            this.alignPanel.Controls.Add(this.label3);
            this.alignPanel.Controls.Add(this.fName);
            this.alignPanel.Controls.Add(this.label1);
            this.alignPanel.Controls.Add(this.guna2Separator1);
            this.alignPanel.Controls.Add(this.closeBtn);
            this.alignPanel.Controls.Add(this.guna2CircleButton3);
            this.alignPanel.Controls.Add(this.guna2CircleButton2);
            this.alignPanel.Controls.Add(this.guna2CircleButton1);
            this.alignPanel.Controls.Add(this.itemBox);
            this.alignPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.alignPanel.Location = new System.Drawing.Point(0, 0);
            this.alignPanel.Name = "alignPanel";
            this.alignPanel.Size = new System.Drawing.Size(267, 333);
            this.alignPanel.TabIndex = 0;
            this.alignPanel.UseTransparentBackground = true;
            // 
            // iName
            // 
            this.iName.Font = new System.Drawing.Font("Cascadia Mono", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iName.Location = new System.Drawing.Point(20, 208);
            this.iName.Name = "iName";
            this.iName.Size = new System.Drawing.Size(224, 14);
            this.iName.TabIndex = 10;
            this.iName.Text = "NAME_EX";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Cascadia Mono", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(20, 194);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(77, 16);
            this.label4.TabIndex = 9;
            this.label4.Text = "Item Name:";
            // 
            // dColors
            // 
            this.dColors.Font = new System.Drawing.Font("Cascadia Mono", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dColors.Location = new System.Drawing.Point(20, 295);
            this.dColors.Name = "dColors";
            this.dColors.Size = new System.Drawing.Size(224, 14);
            this.dColors.TabIndex = 8;
            this.dColors.Text = "#FFFFFF";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Cascadia Mono", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(20, 281);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(126, 16);
            this.label3.TabIndex = 7;
            this.label3.Text = "Default Color(s):";
            // 
            // fName
            // 
            this.fName.Font = new System.Drawing.Font("Cascadia Mono", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fName.Location = new System.Drawing.Point(20, 251);
            this.fName.Name = "fName";
            this.fName.Size = new System.Drawing.Size(224, 14);
            this.fName.TabIndex = 6;
            this.fName.Text = "msp2_sample_preview";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Cascadia Mono", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(20, 237);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "File Name:";
            // 
            // guna2Separator1
            // 
            this.guna2Separator1.Location = new System.Drawing.Point(23, 176);
            this.guna2Separator1.Name = "guna2Separator1";
            this.guna2Separator1.Size = new System.Drawing.Size(221, 10);
            this.guna2Separator1.TabIndex = 5;
            // 
            // closeBtn
            // 
            this.closeBtn.Animated = true;
            this.closeBtn.BackColor = System.Drawing.Color.Transparent;
            this.closeBtn.BorderColor = System.Drawing.Color.Empty;
            this.closeBtn.BorderThickness = 3;
            this.closeBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.closeBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.closeBtn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.closeBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.closeBtn.FillColor = System.Drawing.Color.LightCoral;
            this.closeBtn.Font = new System.Drawing.Font("Consolas", 9.25F);
            this.closeBtn.ForeColor = System.Drawing.Color.White;
            this.closeBtn.Image = ((System.Drawing.Image)(resources.GetObject("closeBtn.Image")));
            this.closeBtn.ImageSize = new System.Drawing.Size(16, 16);
            this.closeBtn.Location = new System.Drawing.Point(234, 3);
            this.closeBtn.Name = "closeBtn";
            this.closeBtn.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.closeBtn.Size = new System.Drawing.Size(30, 30);
            this.closeBtn.TabIndex = 4;
            this.closeBtn.UseTransparentBackground = true;
            this.closeBtn.Click += new System.EventHandler(this.closeBtn_Click);
            // 
            // guna2CircleButton3
            // 
            this.guna2CircleButton3.Animated = true;
            this.guna2CircleButton3.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2CircleButton3.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2CircleButton3.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2CircleButton3.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2CircleButton3.FillColor = System.Drawing.Color.Gainsboro;
            this.guna2CircleButton3.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.guna2CircleButton3.ForeColor = System.Drawing.Color.White;
            this.guna2CircleButton3.Location = new System.Drawing.Point(163, 140);
            this.guna2CircleButton3.Name = "guna2CircleButton3";
            this.guna2CircleButton3.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.guna2CircleButton3.Size = new System.Drawing.Size(30, 30);
            this.guna2CircleButton3.TabIndex = 3;
            this.toolTip.SetToolTip(this.guna2CircleButton3, "Transparent Background");
            this.guna2CircleButton3.UseTransparentBackground = true;
            this.guna2CircleButton3.Click += new System.EventHandler(this.guna2CircleButton3_Click);
            // 
            // guna2CircleButton2
            // 
            this.guna2CircleButton2.Animated = true;
            this.guna2CircleButton2.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2CircleButton2.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2CircleButton2.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2CircleButton2.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2CircleButton2.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.guna2CircleButton2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.guna2CircleButton2.ForeColor = System.Drawing.Color.White;
            this.guna2CircleButton2.Location = new System.Drawing.Point(118, 140);
            this.guna2CircleButton2.Name = "guna2CircleButton2";
            this.guna2CircleButton2.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.guna2CircleButton2.Size = new System.Drawing.Size(30, 30);
            this.guna2CircleButton2.TabIndex = 2;
            this.toolTip.SetToolTip(this.guna2CircleButton2, "MSP2 Background");
            this.guna2CircleButton2.UseTransparentBackground = true;
            this.guna2CircleButton2.Click += new System.EventHandler(this.guna2CircleButton2_Click);
            // 
            // guna2CircleButton1
            // 
            this.guna2CircleButton1.Animated = true;
            this.guna2CircleButton1.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2CircleButton1.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2CircleButton1.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2CircleButton1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2CircleButton1.FillColor = System.Drawing.Color.Black;
            this.guna2CircleButton1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.guna2CircleButton1.ForeColor = System.Drawing.Color.White;
            this.guna2CircleButton1.Location = new System.Drawing.Point(73, 140);
            this.guna2CircleButton1.Name = "guna2CircleButton1";
            this.guna2CircleButton1.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.guna2CircleButton1.Size = new System.Drawing.Size(30, 30);
            this.guna2CircleButton1.TabIndex = 1;
            this.toolTip.SetToolTip(this.guna2CircleButton1, "Dark Background");
            this.guna2CircleButton1.UseTransparentBackground = true;
            this.guna2CircleButton1.Click += new System.EventHandler(this.guna2CircleButton1_Click);
            // 
            // itemBox
            // 
            this.itemBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.itemBox.Location = new System.Drawing.Point(73, 14);
            this.itemBox.Name = "itemBox";
            this.itemBox.Size = new System.Drawing.Size(120, 120);
            this.itemBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.itemBox.TabIndex = 0;
            this.itemBox.TabStop = false;
            this.itemBox.WaitOnLoad = true;
            // 
            // toolTip
            // 
            this.toolTip.AllowLinksHandling = true;
            this.toolTip.MaximumSize = new System.Drawing.Size(0, 0);
            // 
            // ItemInfoFrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(267, 333);
            this.Controls.Add(this.alignPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ItemInfoFrm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "ItemInfo";
            this.alignPanel.ResumeLayout(false);
            this.alignPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.itemBox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2AnimateWindow animater;
        private Guna.UI2.WinForms.Guna2Panel alignPanel;
        private System.Windows.Forms.PictureBox itemBox;
        private Guna.UI2.WinForms.Guna2CircleButton guna2CircleButton1;
        private Guna.UI2.WinForms.Guna2CircleButton guna2CircleButton3;
        private Guna.UI2.WinForms.Guna2CircleButton guna2CircleButton2;
        private Guna.UI2.WinForms.Guna2HtmlToolTip toolTip;
        private Guna.UI2.WinForms.Guna2CircleButton closeBtn;
        private Guna.UI2.WinForms.Guna2Separator guna2Separator1;
        private System.Windows.Forms.Label fName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label dColors;
        private System.Windows.Forms.Label iName;
        private System.Windows.Forms.Label label4;
    }
}