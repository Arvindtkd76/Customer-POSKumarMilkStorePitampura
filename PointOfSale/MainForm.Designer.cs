namespace PointOfSale
{
    partial class MainForm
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
            this.mPanel = new MetroFramework.Controls.MetroPanel();
            this.metroBack = new MetroFramework.Controls.MetroLink();
            this.lblLogin = new MetroFramework.Controls.MetroLabel();
            this.metroStyleManager1 = new MetroFramework.Components.MetroStyleManager(this.components);
            this.pingBackgroundWorker = new System.ComponentModel.BackgroundWorker();
            this.layoutControl1 = new DevComponents.DotNetBar.Layout.LayoutControl();
            this.layoutControlItem1 = new DevComponents.DotNetBar.Layout.LayoutControlItem();
            this.AutoBackupBackgroundWorker = new System.ComponentModel.BackgroundWorker();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.metroStyleManager1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            this.SuspendLayout();
            // 
            // mPanel
            // 
            this.mPanel.BackColor = System.Drawing.Color.LightGray;
            this.mPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mPanel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mPanel.HorizontalScrollbarBarColor = true;
            this.mPanel.HorizontalScrollbarHighlightOnWheel = false;
            this.mPanel.HorizontalScrollbarSize = 10;
            this.mPanel.Location = new System.Drawing.Point(1, 1);
            this.mPanel.Margin = new System.Windows.Forms.Padding(0);
            this.mPanel.Name = "mPanel";
            this.mPanel.Size = new System.Drawing.Size(884, 668);
            this.mPanel.TabIndex = 0;
            this.mPanel.UseCustomBackColor = true;
            this.mPanel.UseCustomForeColor = true;
            this.mPanel.UseStyleColors = true;
            this.mPanel.VerticalScrollbarBarColor = true;
            this.mPanel.VerticalScrollbarHighlightOnWheel = false;
            this.mPanel.VerticalScrollbarSize = 10;
            // 
            // metroBack
            // 
            this.metroBack.FontSize = MetroFramework.MetroLinkSize.Tall;
            this.metroBack.Image = global::PointOfSale.Properties.Resources.backnew;
            this.metroBack.ImageSize = 55;
            this.metroBack.Location = new System.Drawing.Point(2, 5);
            this.metroBack.Name = "metroBack";
            this.metroBack.Size = new System.Drawing.Size(103, 53);
            this.metroBack.TabIndex = 1;
            this.metroBack.UseSelectable = true;
            this.metroBack.Click += new System.EventHandler(this.metroBack_Click);
            // 
            // lblLogin
            // 
            this.lblLogin.AutoSize = true;
            this.lblLogin.Location = new System.Drawing.Point(681, 20);
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.Size = new System.Drawing.Size(0, 0);
            this.lblLogin.TabIndex = 2;
            // 
            // metroStyleManager1
            // 
            this.metroStyleManager1.Owner = this;
            // 
            // pingBackgroundWorker
            // 
            this.pingBackgroundWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.pingBackgroundWorker_DoWork);
            // 
            // layoutControl1
            // 
            this.layoutControl1.Controls.Add(this.mPanel);
            this.layoutControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControl1.Location = new System.Drawing.Point(20, 60);
            this.layoutControl1.Margin = new System.Windows.Forms.Padding(1);
            this.layoutControl1.Name = "layoutControl1";
            // 
            // 
            // 
            this.layoutControl1.RootGroup.Items.AddRange(new DevComponents.DotNetBar.Layout.LayoutItemBase[] {
            this.layoutControlItem1});
            this.layoutControl1.Size = new System.Drawing.Size(886, 670);
            this.layoutControl1.TabIndex = 3;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.mPanel;
            this.layoutControlItem1.Height = 100;
            this.layoutControlItem1.HeightType = DevComponents.DotNetBar.Layout.eLayoutSizeType.Percent;
            this.layoutControlItem1.MinSize = new System.Drawing.Size(64, 18);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Padding = new System.Windows.Forms.Padding(1);
            this.layoutControlItem1.Width = 100;
            this.layoutControlItem1.WidthType = DevComponents.DotNetBar.Layout.eLayoutSizeType.Percent;
            // 
            // AutoBackupBackgroundWorker
            // 
            this.AutoBackupBackgroundWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.AutoBackupBackgroundWorker_DoWork);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BorderStyle = MetroFramework.Forms.MetroFormBorderStyle.FixedSingle;
            this.ClientSize = new System.Drawing.Size(926, 750);
            this.Controls.Add(this.layoutControl1);
            this.Controls.Add(this.lblLogin);
            this.Controls.Add(this.metroBack);
            this.Name = "MainForm";
            this.ShowInTaskbar = false;
            this.Text = "              Point Of Sale Dashboard";
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.metroStyleManager1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private MetroFramework.Controls.MetroPanel mPanel;
        private MetroFramework.Controls.MetroLink metroBack;
        private MetroFramework.Controls.MetroLabel lblLogin;
        private MetroFramework.Components.MetroStyleManager metroStyleManager1;
        private System.ComponentModel.BackgroundWorker pingBackgroundWorker;
        private DevComponents.DotNetBar.Layout.LayoutControl layoutControl1;
        private DevComponents.DotNetBar.Layout.LayoutControlItem layoutControlItem1;
        private System.ComponentModel.BackgroundWorker AutoBackupBackgroundWorker;
        private System.Windows.Forms.Timer timer1;
    }
}