namespace CashExpert.WindowsUI.Controls.AdminTabs
{
    partial class UcSettingsBarcode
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
            DevExpress.XtraEditors.LabelControl labelControl1;
            DevExpress.XtraEditors.LabelControl labelControl2;
            DevExpress.XtraEditors.LabelControl labelControl3;
            DevExpress.XtraEditors.LabelControl labelControl4;
            DevExpress.XtraEditors.LabelControl labelControl5;
            this.txtBarcodeStartIndex = new DevExpress.XtraEditors.TextEdit();
            this.txtCompleteTimeout = new DevExpress.XtraEditors.TextEdit();
            this.txtQuantityLength = new DevExpress.XtraEditors.TextEdit();
            this.txtQuantityStartIndex = new DevExpress.XtraEditors.TextEdit();
            this.txtBarcodeLength = new DevExpress.XtraEditors.TextEdit();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            labelControl1 = new DevExpress.XtraEditors.LabelControl();
            labelControl2 = new DevExpress.XtraEditors.LabelControl();
            labelControl3 = new DevExpress.XtraEditors.LabelControl();
            labelControl4 = new DevExpress.XtraEditors.LabelControl();
            labelControl5 = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.txtBarcodeStartIndex.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCompleteTimeout.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtQuantityLength.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtQuantityStartIndex.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBarcodeLength.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // labelControl1
            // 
            labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 10F);
            labelControl1.Appearance.Options.UseFont = true;
            labelControl1.Location = new System.Drawing.Point(4, 7);
            labelControl1.Margin = new System.Windows.Forms.Padding(4);
            labelControl1.Name = "labelControl1";
            labelControl1.Size = new System.Drawing.Size(236, 17);
            labelControl1.TabIndex = 0;
            labelControl1.Text = "შტრიხ-კოდირების დაწყების ინდექსი:";
            // 
            // labelControl2
            // 
            labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 10F);
            labelControl2.Appearance.Options.UseFont = true;
            labelControl2.Location = new System.Drawing.Point(4, 37);
            labelControl2.Margin = new System.Windows.Forms.Padding(4);
            labelControl2.Name = "labelControl2";
            labelControl2.Size = new System.Drawing.Size(137, 17);
            labelControl2.TabIndex = 3;
            labelControl2.Text = "შტრიხ-კოდის სიგრძე:";
            // 
            // labelControl3
            // 
            labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 10F);
            labelControl3.Appearance.Options.UseFont = true;
            labelControl3.Location = new System.Drawing.Point(4, 67);
            labelControl3.Margin = new System.Windows.Forms.Padding(4);
            labelControl3.Name = "labelControl3";
            labelControl3.Size = new System.Drawing.Size(200, 17);
            labelControl3.TabIndex = 5;
            labelControl3.Text = "რაოდენობის დაწყების ინდექსი:";
            // 
            // labelControl4
            // 
            labelControl4.Appearance.Font = new System.Drawing.Font("Tahoma", 10F);
            labelControl4.Appearance.Options.UseFont = true;
            labelControl4.Location = new System.Drawing.Point(4, 97);
            labelControl4.Margin = new System.Windows.Forms.Padding(4);
            labelControl4.Name = "labelControl4";
            labelControl4.Size = new System.Drawing.Size(130, 17);
            labelControl4.TabIndex = 7;
            labelControl4.Text = "რაოდენობის სიგრძე:";
            // 
            // labelControl5
            // 
            labelControl5.Appearance.Font = new System.Drawing.Font("Tahoma", 10F);
            labelControl5.Appearance.Options.UseFont = true;
            labelControl5.Location = new System.Drawing.Point(0, 128);
            labelControl5.Margin = new System.Windows.Forms.Padding(4);
            labelControl5.Name = "labelControl5";
            labelControl5.Size = new System.Drawing.Size(294, 17);
            labelControl5.TabIndex = 9;
            labelControl5.Text = "შტრიხკოდის დასრულების დრო(მილი წამები):";
            // 
            // txtBarcodeStartIndex
            // 
            this.txtBarcodeStartIndex.Location = new System.Drawing.Point(305, 4);
            this.txtBarcodeStartIndex.Margin = new System.Windows.Forms.Padding(4);
            this.txtBarcodeStartIndex.Name = "txtBarcodeStartIndex";
            this.txtBarcodeStartIndex.Properties.AutoHeight = false;
            this.txtBarcodeStartIndex.Properties.Mask.EditMask = "d";
            this.txtBarcodeStartIndex.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.txtBarcodeStartIndex.Properties.MaxLength = 2;
            this.txtBarcodeStartIndex.Size = new System.Drawing.Size(116, 23);
            this.txtBarcodeStartIndex.TabIndex = 1;
            // 
            // txtCompleteTimeout
            // 
            this.txtCompleteTimeout.Location = new System.Drawing.Point(305, 124);
            this.txtCompleteTimeout.Margin = new System.Windows.Forms.Padding(4);
            this.txtCompleteTimeout.Name = "txtCompleteTimeout";
            this.txtCompleteTimeout.Properties.AutoHeight = false;
            this.txtCompleteTimeout.Properties.Mask.EditMask = "d";
            this.txtCompleteTimeout.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.txtCompleteTimeout.Properties.MaxLength = 20;
            this.txtCompleteTimeout.Size = new System.Drawing.Size(116, 23);
            this.txtCompleteTimeout.TabIndex = 10;
            // 
            // txtQuantityLength
            // 
            this.txtQuantityLength.Location = new System.Drawing.Point(305, 94);
            this.txtQuantityLength.Margin = new System.Windows.Forms.Padding(4);
            this.txtQuantityLength.Name = "txtQuantityLength";
            this.txtQuantityLength.Properties.AutoHeight = false;
            this.txtQuantityLength.Properties.Mask.EditMask = "d";
            this.txtQuantityLength.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.txtQuantityLength.Properties.MaxLength = 2;
            this.txtQuantityLength.Size = new System.Drawing.Size(116, 23);
            this.txtQuantityLength.TabIndex = 11;
            // 
            // txtQuantityStartIndex
            // 
            this.txtQuantityStartIndex.Location = new System.Drawing.Point(305, 64);
            this.txtQuantityStartIndex.Margin = new System.Windows.Forms.Padding(4);
            this.txtQuantityStartIndex.Name = "txtQuantityStartIndex";
            this.txtQuantityStartIndex.Properties.AutoHeight = false;
            this.txtQuantityStartIndex.Properties.Mask.EditMask = "d";
            this.txtQuantityStartIndex.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.txtQuantityStartIndex.Properties.MaxLength = 2;
            this.txtQuantityStartIndex.Size = new System.Drawing.Size(116, 23);
            this.txtQuantityStartIndex.TabIndex = 12;
            // 
            // txtBarcodeLength
            // 
            this.txtBarcodeLength.Location = new System.Drawing.Point(305, 34);
            this.txtBarcodeLength.Margin = new System.Windows.Forms.Padding(4);
            this.txtBarcodeLength.Name = "txtBarcodeLength";
            this.txtBarcodeLength.Properties.AutoHeight = false;
            this.txtBarcodeLength.Properties.Mask.EditMask = "d";
            this.txtBarcodeLength.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.txtBarcodeLength.Properties.MaxLength = 2;
            this.txtBarcodeLength.Size = new System.Drawing.Size(116, 23);
            this.txtBarcodeLength.TabIndex = 13;
            // 
            // simpleButton1
            // 
            this.simpleButton1.Location = new System.Drawing.Point(305, 154);
            this.simpleButton1.Margin = new System.Windows.Forms.Padding(4);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.simpleButton1.Size = new System.Drawing.Size(116, 26);
            this.simpleButton1.TabIndex = 14;
            this.simpleButton1.Text = "დაიმახსოვრე";
            this.simpleButton1.Click += new System.EventHandler(this.Save);
            // 
            // UcSettingsBarcode
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.simpleButton1);
            this.Controls.Add(this.txtBarcodeLength);
            this.Controls.Add(this.txtQuantityStartIndex);
            this.Controls.Add(this.txtQuantityLength);
            this.Controls.Add(this.txtCompleteTimeout);
            this.Controls.Add(labelControl5);
            this.Controls.Add(labelControl4);
            this.Controls.Add(labelControl3);
            this.Controls.Add(labelControl2);
            this.Controls.Add(this.txtBarcodeStartIndex);
            this.Controls.Add(labelControl1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "UcSettingsBarcode";
            this.Size = new System.Drawing.Size(440, 246);
            this.Load += new System.EventHandler(this.Loaded);
            ((System.ComponentModel.ISupportInitialize)(this.txtBarcodeStartIndex.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCompleteTimeout.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtQuantityLength.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtQuantityStartIndex.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBarcodeLength.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private DevExpress.XtraEditors.TextEdit txtBarcodeStartIndex;
        private DevExpress.XtraEditors.TextEdit txtCompleteTimeout;
        private DevExpress.XtraEditors.TextEdit txtQuantityLength;
        private DevExpress.XtraEditors.TextEdit txtQuantityStartIndex;
        private DevExpress.XtraEditors.TextEdit txtBarcodeLength;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
    }
}
