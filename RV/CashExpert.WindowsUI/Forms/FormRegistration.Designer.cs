namespace CashExpert.WindowsUI.Forms
{
    partial class FormRegistration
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
            DevExpress.XtraEditors.LabelControl labelControl1;
            DevExpress.XtraEditors.LabelControl labelControl2;
            this.txtHardwareId = new DevExpress.XtraEditors.TextEdit();
            this.txtActivationCode = new DevExpress.XtraEditors.MemoEdit();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            labelControl1 = new DevExpress.XtraEditors.LabelControl();
            labelControl2 = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.txtHardwareId.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtActivationCode.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // labelControl1
            // 
            labelControl1.Location = new System.Drawing.Point(12, 12);
            labelControl1.Name = "labelControl1";
            labelControl1.Size = new System.Drawing.Size(59, 13);
            labelControl1.TabIndex = 0;
            labelControl1.Text = "İdentifikator";
            // 
            // txtHardwareId
            // 
            this.txtHardwareId.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtHardwareId.Location = new System.Drawing.Point(12, 31);
            this.txtHardwareId.Name = "txtHardwareId";
            this.txtHardwareId.Properties.ReadOnly = true;
            this.txtHardwareId.Size = new System.Drawing.Size(425, 20);
            this.txtHardwareId.TabIndex = 1;
            // 
            // labelControl2
            // 
            labelControl2.Location = new System.Drawing.Point(12, 57);
            labelControl2.Name = "labelControl2";
            labelControl2.Size = new System.Drawing.Size(73, 13);
            labelControl2.TabIndex = 2;
            labelControl2.Text = "Lisenziya kodu:";
            // 
            // txtActivationCode
            // 
            this.txtActivationCode.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtActivationCode.Location = new System.Drawing.Point(13, 77);
            this.txtActivationCode.Name = "txtActivationCode";
            this.txtActivationCode.Size = new System.Drawing.Size(424, 63);
            this.txtActivationCode.TabIndex = 3;
            // 
            // simpleButton1
            // 
            this.simpleButton1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.simpleButton1.Location = new System.Drawing.Point(168, 147);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.simpleButton1.Size = new System.Drawing.Size(113, 23);
            this.simpleButton1.TabIndex = 4;
            this.simpleButton1.Text = "Qeydiyyatdan keçir";
            this.simpleButton1.Click += new System.EventHandler(this.RegisterSoftware);
            // 
            // FormRegistration
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(449, 178);
            this.Controls.Add(this.simpleButton1);
            this.Controls.Add(this.txtActivationCode);
            this.Controls.Add(labelControl2);
            this.Controls.Add(this.txtHardwareId);
            this.Controls.Add(labelControl1);
            this.Name = "FormRegistration";
            this.Text = "Proqramın aktivasiyası";
            ((System.ComponentModel.ISupportInitialize)(this.txtHardwareId.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtActivationCode.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.TextEdit txtHardwareId;
        private DevExpress.XtraEditors.MemoEdit txtActivationCode;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
    }
}