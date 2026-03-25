namespace CashExpert.WindowsUI.Controls.AdminTabs
{
    partial class UcReportSettings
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
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.txtLeftPadding = new DevExpress.XtraEditors.TextEdit();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.chkPrintDirectly = new DevExpress.XtraEditors.ToggleSwitch();
            this.chkPrintBarcode = new DevExpress.XtraEditors.ToggleSwitch();
            this.labelControl5 = new DevExpress.XtraEditors.LabelControl();
            this.btnSave = new DevExpress.XtraEditors.SimpleButton();
            this.labelControl6 = new DevExpress.XtraEditors.LabelControl();
            this.comboBoxEdit1 = new DevExpress.XtraEditors.ComboBoxEdit();
            this.txtReportCaption = new DevExpress.XtraEditors.MemoEdit();
            this.txtReportBottom = new DevExpress.XtraEditors.MemoEdit();
            ((System.ComponentModel.ISupportInitialize)(this.txtLeftPadding.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkPrintDirectly.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkPrintBarcode.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.comboBoxEdit1.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtReportCaption.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtReportBottom.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 10F);
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Location = new System.Drawing.Point(3, 5);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(98, 17);
            this.labelControl1.TabIndex = 0;
            this.labelControl1.Text = "ჩეკის სათაური:";
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 10F);
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Location = new System.Drawing.Point(3, 80);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(80, 17);
            this.labelControl2.TabIndex = 3;
            this.labelControl2.Text = "ჩეკის ბოლო:";
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 10F);
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Location = new System.Drawing.Point(3, 182);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(106, 17);
            this.labelControl3.TabIndex = 4;
            this.labelControl3.Text = "მარცხენა სივრცე:";
            // 
            // txtLeftPadding
            // 
            this.txtLeftPadding.EditValue = "5";
            this.txtLeftPadding.Location = new System.Drawing.Point(153, 176);
            this.txtLeftPadding.Name = "txtLeftPadding";
            this.txtLeftPadding.Properties.AutoHeight = false;
            this.txtLeftPadding.Properties.Mask.EditMask = "d";
            this.txtLeftPadding.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.txtLeftPadding.Size = new System.Drawing.Size(121, 20);
            this.txtLeftPadding.TabIndex = 5;
            // 
            // labelControl4
            // 
            this.labelControl4.Appearance.Font = new System.Drawing.Font("Tahoma", 10F);
            this.labelControl4.Appearance.Options.UseFont = true;
            this.labelControl4.Location = new System.Drawing.Point(3, 218);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(119, 17);
            this.labelControl4.TabIndex = 6;
            this.labelControl4.Text = "პირდაპირი ბეჭდვა:";
            // 
            // chkPrintDirectly
            // 
            this.chkPrintDirectly.Location = new System.Drawing.Point(153, 202);
            this.chkPrintDirectly.Name = "chkPrintDirectly";
            this.chkPrintDirectly.Properties.AutoHeight = false;
            this.chkPrintDirectly.Properties.OffText = "Off";
            this.chkPrintDirectly.Properties.OnText = "On";
            this.chkPrintDirectly.Properties.ShowText = false;
            this.chkPrintDirectly.Size = new System.Drawing.Size(95, 31);
            this.chkPrintDirectly.TabIndex = 7;
            // 
            // chkPrintBarcode
            // 
            this.chkPrintBarcode.Location = new System.Drawing.Point(153, 232);
            this.chkPrintBarcode.Name = "chkPrintBarcode";
            this.chkPrintBarcode.Properties.AutoHeight = false;
            this.chkPrintBarcode.Properties.OffText = "Off";
            this.chkPrintBarcode.Properties.OnText = "On";
            this.chkPrintBarcode.Properties.ShowText = false;
            this.chkPrintBarcode.Size = new System.Drawing.Size(95, 32);
            this.chkPrintBarcode.TabIndex = 9;
            // 
            // labelControl5
            // 
            this.labelControl5.Appearance.Font = new System.Drawing.Font("Tahoma", 10F);
            this.labelControl5.Appearance.Options.UseFont = true;
            this.labelControl5.Location = new System.Drawing.Point(3, 240);
            this.labelControl5.Name = "labelControl5";
            this.labelControl5.Size = new System.Drawing.Size(140, 17);
            this.labelControl5.TabIndex = 8;
            this.labelControl5.Text = "შტრიხ-კოდი დაბეჭდე:";
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(153, 270);
            this.btnSave.Name = "btnSave";
            this.btnSave.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.btnSave.Size = new System.Drawing.Size(121, 23);
            this.btnSave.TabIndex = 10;
            this.btnSave.Text = "დაიმახსოვრე";
            this.btnSave.Click += new System.EventHandler(this.Save);
            // 
            // labelControl6
            // 
            this.labelControl6.Appearance.Font = new System.Drawing.Font("Tahoma", 10F);
            this.labelControl6.Appearance.Options.UseFont = true;
            this.labelControl6.Location = new System.Drawing.Point(3, 154);
            this.labelControl6.Name = "labelControl6";
            this.labelControl6.Size = new System.Drawing.Size(71, 17);
            this.labelControl6.TabIndex = 11;
            this.labelControl6.Text = "ჩეკის ტიპი:";
            // 
            // comboBoxEdit1
            // 
            this.comboBoxEdit1.EditValue = "სტანდარტული ჩეკი";
            this.comboBoxEdit1.Location = new System.Drawing.Point(153, 150);
            this.comboBoxEdit1.Name = "comboBoxEdit1";
            this.comboBoxEdit1.Properties.AutoHeight = false;
            this.comboBoxEdit1.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.comboBoxEdit1.Properties.DropDownRows = 1;
            this.comboBoxEdit1.Properties.Items.AddRange(new object[] {
            "სტანდარტული ჩეკი"});
            this.comboBoxEdit1.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.comboBoxEdit1.Size = new System.Drawing.Size(121, 20);
            this.comboBoxEdit1.TabIndex = 12;
            // 
            // txtReportCaption
            // 
            this.txtReportCaption.EditValue = "";
            this.txtReportCaption.Location = new System.Drawing.Point(134, 5);
            this.txtReportCaption.Name = "txtReportCaption";
            this.txtReportCaption.Size = new System.Drawing.Size(370, 68);
            this.txtReportCaption.TabIndex = 13;
            // 
            // txtReportBottom
            // 
            this.txtReportBottom.EditValue = "";
            this.txtReportBottom.Location = new System.Drawing.Point(134, 76);
            this.txtReportBottom.Name = "txtReportBottom";
            this.txtReportBottom.Size = new System.Drawing.Size(370, 68);
            this.txtReportBottom.TabIndex = 14;
            this.txtReportBottom.EditValueChanged += new System.EventHandler(this.txtReportBottom_EditValueChanged);
            // 
            // UcReportSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.txtReportBottom);
            this.Controls.Add(this.txtReportCaption);
            this.Controls.Add(this.comboBoxEdit1);
            this.Controls.Add(this.labelControl6);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.chkPrintBarcode);
            this.Controls.Add(this.labelControl5);
            this.Controls.Add(this.chkPrintDirectly);
            this.Controls.Add(this.labelControl4);
            this.Controls.Add(this.txtLeftPadding);
            this.Controls.Add(this.labelControl3);
            this.Controls.Add(this.labelControl2);
            this.Controls.Add(this.labelControl1);
            this.Name = "UcReportSettings";
            this.Size = new System.Drawing.Size(507, 536);
            ((System.ComponentModel.ISupportInitialize)(this.txtLeftPadding.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkPrintDirectly.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkPrintBarcode.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.comboBoxEdit1.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtReportCaption.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtReportBottom.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.TextEdit txtLeftPadding;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.ToggleSwitch chkPrintDirectly;
        private DevExpress.XtraEditors.ToggleSwitch chkPrintBarcode;
        private DevExpress.XtraEditors.LabelControl labelControl5;
        private DevExpress.XtraEditors.SimpleButton btnSave;
        private DevExpress.XtraEditors.LabelControl labelControl6;
        private DevExpress.XtraEditors.ComboBoxEdit comboBoxEdit1;
        private DevExpress.XtraEditors.MemoEdit txtReportCaption;
        private DevExpress.XtraEditors.MemoEdit txtReportBottom;
    }
}
