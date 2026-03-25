namespace CashExpert.WindowsUI.Views
{
    partial class FormRemainderCalculatorTouch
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
            DevExpress.XtraEditors.LabelControl labelControl3;
            DevExpress.XtraEditors.LabelControl labelControl4;
            this.txtAmount = new DevExpress.XtraEditors.TextEdit();
            this.txtPayment = new DevExpress.XtraEditors.TextEdit();
            this.txtRemainder = new DevExpress.XtraEditors.TextEdit();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            this.ucTouchNumpad1 = new CashExpert.CommonUI.Controls.TouchControls.UcTouchNumpad();
            this.txtCardPayment = new DevExpress.XtraEditors.TextEdit();
            labelControl1 = new DevExpress.XtraEditors.LabelControl();
            labelControl2 = new DevExpress.XtraEditors.LabelControl();
            labelControl3 = new DevExpress.XtraEditors.LabelControl();
            labelControl4 = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.txtAmount.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPayment.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRemainder.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCardPayment.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // labelControl1
            // 
            labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 11F);
            labelControl1.Appearance.Options.UseFont = true;
            labelControl1.Location = new System.Drawing.Point(14, -2);
            labelControl1.Name = "labelControl1";
            labelControl1.Size = new System.Drawing.Size(107, 18);
            labelControl1.TabIndex = 0;
            labelControl1.Text = "საბოლოო ფასი:";
            // 
            // labelControl2
            // 
            labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 11F);
            labelControl2.Appearance.Options.UseFont = true;
            labelControl2.Location = new System.Drawing.Point(14, 90);
            labelControl2.Name = "labelControl2";
            labelControl2.Size = new System.Drawing.Size(129, 18);
            labelControl2.TabIndex = 2;
            labelControl2.Text = "გადახდილი თანხა:";
            // 
            // labelControl3
            // 
            labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 11F);
            labelControl3.Appearance.Options.UseFont = true;
            labelControl3.Location = new System.Drawing.Point(12, 260);
            labelControl3.Name = "labelControl3";
            labelControl3.Size = new System.Drawing.Size(57, 18);
            labelControl3.TabIndex = 4;
            labelControl3.Text = "ნარჩენი:";
            // 
            // labelControl4
            // 
            labelControl4.Appearance.Font = new System.Drawing.Font("Tahoma", 11F);
            labelControl4.Appearance.Options.UseFont = true;
            labelControl4.Location = new System.Drawing.Point(14, 171);
            labelControl4.Name = "labelControl4";
            labelControl4.Size = new System.Drawing.Size(123, 18);
            labelControl4.TabIndex = 9;
            labelControl4.Text = "ბარათის გადახდა:";
            // 
            // txtAmount
            // 
            this.txtAmount.EditValue = "00.00";
            this.txtAmount.Location = new System.Drawing.Point(12, 28);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAmount.Properties.Appearance.Options.UseFont = true;
            this.txtAmount.Properties.AutoHeight = false;
            this.txtAmount.Properties.ReadOnly = true;
            this.txtAmount.Size = new System.Drawing.Size(143, 60);
            this.txtAmount.TabIndex = 1;
            // 
            // txtPayment
            // 
            this.txtPayment.EditValue = "00.00";
            this.txtPayment.Location = new System.Drawing.Point(12, 113);
            this.txtPayment.Name = "txtPayment";
            this.txtPayment.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPayment.Properties.Appearance.Options.UseFont = true;
            this.txtPayment.Properties.AutoHeight = false;
            this.txtPayment.Properties.Mask.EditMask = "n";
            this.txtPayment.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.txtPayment.Properties.MaxLength = 9;
            this.txtPayment.Size = new System.Drawing.Size(143, 60);
            this.txtPayment.TabIndex = 3;
            this.txtPayment.EditValueChanged += new System.EventHandler(this.PaymentChanged);
            // 
            // txtRemainder
            // 
            this.txtRemainder.EditValue = "00.00";
            this.txtRemainder.Location = new System.Drawing.Point(12, 279);
            this.txtRemainder.Name = "txtRemainder";
            this.txtRemainder.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRemainder.Properties.Appearance.Options.UseFont = true;
            this.txtRemainder.Properties.AutoHeight = false;
            this.txtRemainder.Properties.ReadOnly = true;
            this.txtRemainder.Size = new System.Drawing.Size(143, 60);
            this.txtRemainder.TabIndex = 5;
            // 
            // simpleButton1
            // 
            this.simpleButton1.Appearance.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.simpleButton1.Appearance.Options.UseFont = true;
            this.simpleButton1.Location = new System.Drawing.Point(14, 345);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.simpleButton1.Size = new System.Drawing.Size(451, 68);
            this.simpleButton1.TabIndex = 6;
            this.simpleButton1.Text = "თანხმობა";
            this.simpleButton1.Click += new System.EventHandler(this.simpleButton1_Click);
            // 
            // ucTouchNumpad1
            // 
            this.ucTouchNumpad1.Location = new System.Drawing.Point(169, 38);
            this.ucTouchNumpad1.Margin = new System.Windows.Forms.Padding(0);
            this.ucTouchNumpad1.Name = "ucTouchNumpad1";
            this.ucTouchNumpad1.Size = new System.Drawing.Size(296, 301);
            this.ucTouchNumpad1.TabIndex = 7;
            // 
            // txtCardPayment
            // 
            this.txtCardPayment.EditValue = "00.00";
            this.txtCardPayment.Location = new System.Drawing.Point(12, 194);
            this.txtCardPayment.Name = "txtCardPayment";
            this.txtCardPayment.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCardPayment.Properties.Appearance.Options.UseFont = true;
            this.txtCardPayment.Properties.AutoHeight = false;
            this.txtCardPayment.Properties.Mask.EditMask = "n";
            this.txtCardPayment.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.txtCardPayment.Properties.MaxLength = 9;
            this.txtCardPayment.Size = new System.Drawing.Size(143, 60);
            this.txtCardPayment.TabIndex = 8;
            this.txtCardPayment.TextChanged += new System.EventHandler(this.PaymentChanged);
            // 
            // FormRemainderCalculatorTouch
            // 
            this.AcceptButton = this.simpleButton1;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(477, 423);
            this.Controls.Add(labelControl4);
            this.Controls.Add(this.txtCardPayment);
            this.Controls.Add(this.simpleButton1);
            this.Controls.Add(this.txtRemainder);
            this.Controls.Add(labelControl3);
            this.Controls.Add(this.txtPayment);
            this.Controls.Add(labelControl2);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(labelControl1);
            this.Controls.Add(this.ucTouchNumpad1);
            this.Name = "FormRemainderCalculatorTouch";
            this.Text = "ნარჩენის გამოანგარიშება";
            this.Load += new System.EventHandler(this.Loaded);
            ((System.ComponentModel.ISupportInitialize)(this.txtAmount.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPayment.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRemainder.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCardPayment.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.TextEdit txtAmount;
        private DevExpress.XtraEditors.TextEdit txtPayment;
        private DevExpress.XtraEditors.TextEdit txtRemainder;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        private CommonUI.Controls.TouchControls.UcTouchNumpad ucTouchNumpad1;
        private DevExpress.XtraEditors.TextEdit txtCardPayment;
    }
}