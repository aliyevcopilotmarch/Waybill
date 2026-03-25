namespace CashExpert.WindowsUI.Controls.AdminTabs
{
    partial class UcSettingsInvoiceGrid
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UcSettingsInvoiceGrid));
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.txtFontName = new DevExpress.XtraEditors.TextEdit();
            this.btnOpenFont = new DevExpress.XtraEditors.SimpleButton();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.chkAllowContext = new DevExpress.XtraEditors.ToggleSwitch();
            this.simpleButton2 = new DevExpress.XtraEditors.SimpleButton();
            this.font = new System.Windows.Forms.FontDialog();
            ((System.ComponentModel.ISupportInitialize)(this.txtFontName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkAllowContext.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // labelControl1
            // 
            this.labelControl1.Location = new System.Drawing.Point(3, 6);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(99, 13);
            this.labelControl1.TabIndex = 0;
            this.labelControl1.Text = "ხაზების შრიფტი:";
            // 
            // txtFontName
            // 
            this.txtFontName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFontName.Location = new System.Drawing.Point(228, 3);
            this.txtFontName.Name = "txtFontName";
            this.txtFontName.Properties.AutoHeight = false;
            this.txtFontName.Properties.ReadOnly = true;
            this.txtFontName.Size = new System.Drawing.Size(351, 20);
            this.txtFontName.TabIndex = 1;
            // 
            // btnOpenFont
            // 
            this.btnOpenFont.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOpenFont.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnOpenFont.ImageOptions.Image")));
            this.btnOpenFont.Location = new System.Drawing.Point(585, 3);
            this.btnOpenFont.Name = "btnOpenFont";
            this.btnOpenFont.Size = new System.Drawing.Size(24, 20);
            this.btnOpenFont.TabIndex = 2;
            this.btnOpenFont.Click += new System.EventHandler(this.OpenFont);
            // 
            // labelControl2
            // 
            this.labelControl2.Location = new System.Drawing.Point(3, 38);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(195, 13);
            this.labelControl2.TabIndex = 3;
            this.labelControl2.Text = "კონტექსტური მენიუზე ნება მიეცი:";
            // 
            // chkAllowContext
            // 
            this.chkAllowContext.Location = new System.Drawing.Point(228, 29);
            this.chkAllowContext.Name = "chkAllowContext";
            this.chkAllowContext.Properties.OffText = "Off";
            this.chkAllowContext.Properties.OnText = "On";
            this.chkAllowContext.Properties.ShowText = false;
            this.chkAllowContext.Size = new System.Drawing.Size(95, 24);
            this.chkAllowContext.TabIndex = 4;
            // 
            // simpleButton2
            // 
            this.simpleButton2.Location = new System.Drawing.Point(3, 73);
            this.simpleButton2.Name = "simpleButton2";
            this.simpleButton2.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.simpleButton2.Size = new System.Drawing.Size(97, 23);
            this.simpleButton2.TabIndex = 5;
            this.simpleButton2.Text = "დაიმახსოვრე";
            this.simpleButton2.Click += new System.EventHandler(this.Save);
            // 
            // UcSettingsInvoiceGrid
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.simpleButton2);
            this.Controls.Add(this.chkAllowContext);
            this.Controls.Add(this.labelControl2);
            this.Controls.Add(this.btnOpenFont);
            this.Controls.Add(this.txtFontName);
            this.Controls.Add(this.labelControl1);
            this.Name = "UcSettingsInvoiceGrid";
            this.Size = new System.Drawing.Size(612, 378);
            this.Load += new System.EventHandler(this.Loaded);
            ((System.ComponentModel.ISupportInitialize)(this.txtFontName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkAllowContext.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.TextEdit txtFontName;
        private DevExpress.XtraEditors.SimpleButton btnOpenFont;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.ToggleSwitch chkAllowContext;
        private DevExpress.XtraEditors.SimpleButton simpleButton2;
        private System.Windows.Forms.FontDialog font;
    }
}
