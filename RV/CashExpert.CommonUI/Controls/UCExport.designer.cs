using DevExpress.XtraEditors;

namespace CashierRemoteViewer.Controls
{
    partial class UCExport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UCExport));
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip();
            this.menuExcel = new System.Windows.Forms.ToolStripMenuItem();
            this.menuPdf = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHtml = new System.Windows.Forms.ToolStripMenuItem();
            this.menuText = new System.Windows.Forms.ToolStripMenuItem();
            this.btnExport = new DevExpress.XtraEditors.SimpleButton();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuExcel,
            this.menuPdf,
            this.menuHtml,
            this.menuText});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(118, 132);
            // 
            // menuExcel
            // 
            this.menuExcel.Image = ((System.Drawing.Image)(resources.GetObject("menuExcel.Image")));
            this.menuExcel.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.menuExcel.Name = "menuExcel";
            this.menuExcel.Size = new System.Drawing.Size(117, 32);
            this.menuExcel.Text = "Excel";
            this.menuExcel.Click += new System.EventHandler(this.MenuItemsClick);
            // 
            // menuPdf
            // 
            this.menuPdf.Image = ((System.Drawing.Image)(resources.GetObject("menuPdf.Image")));
            this.menuPdf.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.menuPdf.Name = "menuPdf";
            this.menuPdf.Size = new System.Drawing.Size(117, 32);
            this.menuPdf.Text = "PDF";
            this.menuPdf.Click += new System.EventHandler(this.MenuItemsClick);
            // 
            // menuHtml
            // 
            this.menuHtml.Image = ((System.Drawing.Image)(resources.GetObject("menuHtml.Image")));
            this.menuHtml.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.menuHtml.Name = "menuHtml";
            this.menuHtml.Size = new System.Drawing.Size(117, 32);
            this.menuHtml.Text = "HTML";
            this.menuHtml.Click += new System.EventHandler(this.MenuItemsClick);
            // 
            // menuText
            // 
            this.menuText.Image = ((System.Drawing.Image)(resources.GetObject("menuText.Image")));
            this.menuText.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.menuText.Name = "menuText";
            this.menuText.Size = new System.Drawing.Size(117, 32);
            this.menuText.Text = "Mətn";
            this.menuText.Click += new System.EventHandler(this.MenuItemsClick);
            // 
            // btnExport
            // 
            this.btnExport.AllowFocus = false;
            this.btnExport.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.btnExport.Appearance.Options.UseFont = true;
            this.btnExport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnExport.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnExport.ImageOptions.Image")));
            this.btnExport.Location = new System.Drawing.Point(0, 0);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(120, 23);
            this.btnExport.TabIndex = 0;
            this.btnExport.Text = "Eksport et";
            this.btnExport.Click += new System.EventHandler(this.ButtonClick);
            // 
            // UCExport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btnExport);
            this.Name = "UCExport";
            this.Size = new System.Drawing.Size(120, 23);
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private SimpleButton btnExport;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuExcel;
        private System.Windows.Forms.ToolStripMenuItem menuPdf;
        private System.Windows.Forms.ToolStripMenuItem menuHtml;
        private System.Windows.Forms.ToolStripMenuItem menuText;
    }
}
