namespace Msp2AssetScraper2._0.Forms
{
    partial class ItemSearchFrm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ItemSearchFrm));
            this.guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.closeBtn = new Guna.UI2.WinForms.Guna2CircleButton();
            this.assetsTxt = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2Separator1 = new Guna.UI2.WinForms.Guna2Separator();
            this.fromId = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.toId = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.guna2Separator2 = new Guna.UI2.WinForms.Guna2Separator();
            this.actorInvenTxt = new Guna.UI2.WinForms.Guna2TextBox();
            this.execBtn = new Guna.UI2.WinForms.Guna2Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.fromId)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.toId)).BeginInit();
            this.SuspendLayout();
            // 
            // guna2BorderlessForm1
            // 
            this.guna2BorderlessForm1.AnimateWindow = true;
            this.guna2BorderlessForm1.BorderRadius = 6;
            this.guna2BorderlessForm1.ContainerControl = this;
            this.guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6D;
            this.guna2BorderlessForm1.DragForm = false;
            this.guna2BorderlessForm1.ResizeForm = false;
            this.guna2BorderlessForm1.TransparentWhileDrag = true;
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
            this.closeBtn.TabIndex = 6;
            this.closeBtn.UseTransparentBackground = true;
            this.closeBtn.Click += new System.EventHandler(this.closeBtn_Click);
            // 
            // assetsTxt
            // 
            this.assetsTxt.Animated = true;
            this.assetsTxt.BorderRadius = 6;
            this.assetsTxt.BorderThickness = 2;
            this.assetsTxt.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.assetsTxt.DefaultText = "";
            this.assetsTxt.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.assetsTxt.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.assetsTxt.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.assetsTxt.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.assetsTxt.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.assetsTxt.Font = new System.Drawing.Font("Cascadia Mono", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.assetsTxt.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.assetsTxt.Location = new System.Drawing.Point(12, 53);
            this.assetsTxt.Multiline = true;
            this.assetsTxt.Name = "assetsTxt";
            this.assetsTxt.PasswordChar = '\0';
            this.assetsTxt.PlaceholderText = "Asset Names (Separate by commas)";
            this.assetsTxt.SelectedText = "";
            this.assetsTxt.Size = new System.Drawing.Size(243, 71);
            this.assetsTxt.TabIndex = 7;
            // 
            // guna2Separator1
            // 
            this.guna2Separator1.FillThickness = 2;
            this.guna2Separator1.Location = new System.Drawing.Point(12, 132);
            this.guna2Separator1.Name = "guna2Separator1";
            this.guna2Separator1.Size = new System.Drawing.Size(243, 10);
            this.guna2Separator1.TabIndex = 8;
            // 
            // fromId
            // 
            this.fromId.BackColor = System.Drawing.Color.Transparent;
            this.fromId.BorderRadius = 6;
            this.fromId.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.fromId.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.fromId.Location = new System.Drawing.Point(103, 166);
            this.fromId.Maximum = new decimal(new int[] {
            99999,
            0,
            0,
            0});
            this.fromId.Name = "fromId";
            this.fromId.Size = new System.Drawing.Size(60, 25);
            this.fromId.TabIndex = 9;
            this.fromId.ValueChanged += new System.EventHandler(this.fromId_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Cascadia Mono", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(109, 147);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 16);
            this.label1.TabIndex = 10;
            this.label1.Text = "FromID";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Cascadia Mono", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(116, 194);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 16);
            this.label2.TabIndex = 12;
            this.label2.Text = "ToID";
            // 
            // toId
            // 
            this.toId.BackColor = System.Drawing.Color.Transparent;
            this.toId.BorderRadius = 6;
            this.toId.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.toId.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.toId.Location = new System.Drawing.Point(103, 213);
            this.toId.Maximum = new decimal(new int[] {
            99999,
            0,
            0,
            0});
            this.toId.Name = "toId";
            this.toId.Size = new System.Drawing.Size(60, 25);
            this.toId.TabIndex = 11;
            this.toId.ValueChanged += new System.EventHandler(this.toId_ValueChanged);
            // 
            // guna2Separator2
            // 
            this.guna2Separator2.FillThickness = 2;
            this.guna2Separator2.Location = new System.Drawing.Point(12, 246);
            this.guna2Separator2.Name = "guna2Separator2";
            this.guna2Separator2.Size = new System.Drawing.Size(243, 10);
            this.guna2Separator2.TabIndex = 13;
            // 
            // actorInvenTxt
            // 
            this.actorInvenTxt.Animated = true;
            this.actorInvenTxt.BorderRadius = 6;
            this.actorInvenTxt.BorderThickness = 2;
            this.actorInvenTxt.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.actorInvenTxt.DefaultText = "";
            this.actorInvenTxt.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.actorInvenTxt.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.actorInvenTxt.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.actorInvenTxt.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.actorInvenTxt.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.actorInvenTxt.Font = new System.Drawing.Font("Cascadia Mono", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.actorInvenTxt.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.actorInvenTxt.Location = new System.Drawing.Point(12, 264);
            this.actorInvenTxt.Name = "actorInvenTxt";
            this.actorInvenTxt.PasswordChar = '\0';
            this.actorInvenTxt.PlaceholderText = "Actor Name For Inventory Search";
            this.actorInvenTxt.SelectedText = "";
            this.actorInvenTxt.Size = new System.Drawing.Size(243, 38);
            this.actorInvenTxt.TabIndex = 14;
            this.actorInvenTxt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // execBtn
            // 
            this.execBtn.Animated = true;
            this.execBtn.BorderRadius = 6;
            this.execBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.execBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.execBtn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.execBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.execBtn.Font = new System.Drawing.Font("Cascadia Mono", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.execBtn.ForeColor = System.Drawing.Color.White;
            this.execBtn.Location = new System.Drawing.Point(12, 355);
            this.execBtn.Name = "execBtn";
            this.execBtn.Size = new System.Drawing.Size(243, 38);
            this.execBtn.TabIndex = 15;
            this.execBtn.Text = "Initiate Search";
            this.execBtn.Click += new System.EventHandler(this.execBtn_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Cascadia Mono", 9.75F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(41, 3);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(184, 17);
            this.label3.TabIndex = 16;
            this.label3.Text = "CHOOSE A SEARCH OPTION";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Cascadia Mono", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(25, 318);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(217, 32);
            this.label4.TabIndex = 17;
            this.label4.Text = "When you\'re all set, click the\r\nbutton!";
            // 
            // ItemSearchFrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(267, 405);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.execBtn);
            this.Controls.Add(this.actorInvenTxt);
            this.Controls.Add(this.guna2Separator2);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.toId);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.fromId);
            this.Controls.Add(this.guna2Separator1);
            this.Controls.Add(this.assetsTxt);
            this.Controls.Add(this.closeBtn);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ItemSearchFrm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SearchFrm";
            ((System.ComponentModel.ISupportInitialize)(this.fromId)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.toId)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        private Guna.UI2.WinForms.Guna2CircleButton closeBtn;
        private Guna.UI2.WinForms.Guna2TextBox assetsTxt;
        private Guna.UI2.WinForms.Guna2Separator guna2Separator1;
        private Guna.UI2.WinForms.Guna2NumericUpDown fromId;
        private Guna.UI2.WinForms.Guna2Separator guna2Separator2;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2NumericUpDown toId;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2TextBox actorInvenTxt;
        private System.Windows.Forms.Label label3;
        private Guna.UI2.WinForms.Guna2Button execBtn;
        private System.Windows.Forms.Label label4;
    }
}