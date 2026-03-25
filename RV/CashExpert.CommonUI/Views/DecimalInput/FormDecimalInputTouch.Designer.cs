namespace CashExpert.CommonUI.Views
{
    partial class FormDecimalInputTouch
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
            this.txtValue = new DevExpress.XtraEditors.TextEdit();
            this.btnDopdop = new DevExpress.XtraEditors.SimpleButton();
            this.ucTouchNumpad1 = new CashExpert.CommonUI.Controls.TouchControls.UcTouchNumpad();
            ((System.ComponentModel.ISupportInitialize)(this.txtValue.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // txtValue
            // 
            this.txtValue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtValue.EditValue = "0.0";
            this.txtValue.Location = new System.Drawing.Point(12, 12);
            this.txtValue.Name = "txtValue";
            this.txtValue.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtValue.Properties.Appearance.Options.UseFont = true;
            this.txtValue.Properties.AutoHeight = false;
            this.txtValue.Properties.Mask.EditMask = "n";
            this.txtValue.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.txtValue.Properties.MaxLength = 7;
            this.txtValue.Size = new System.Drawing.Size(244, 50);
            this.txtValue.TabIndex = 0;
            this.txtValue.Spin += new DevExpress.XtraEditors.Controls.SpinEventHandler(this.Spining);
            // 
            // btnDopdop
            // 
            this.btnDopdop.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDopdop.Appearance.Font = new System.Drawing.Font("Tahoma", 15F);
            this.btnDopdop.Appearance.Options.UseFont = true;
            this.btnDopdop.Location = new System.Drawing.Point(12, 322);
            this.btnDopdop.Name = "btnDopdop";
            this.btnDopdop.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.btnDopdop.Size = new System.Drawing.Size(244, 61);
            this.btnDopdop.TabIndex = 2;
            this.btnDopdop.Text = "თანხმობა\r\n";
            this.btnDopdop.Click += new System.EventHandler(this.ButtonsClick);
            // 
            // ucTouchNumpad1
            // 
            this.ucTouchNumpad1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ucTouchNumpad1.Location = new System.Drawing.Point(12, 73);
            this.ucTouchNumpad1.Margin = new System.Windows.Forms.Padding(0);
            this.ucTouchNumpad1.Name = "ucTouchNumpad1";
            this.ucTouchNumpad1.Size = new System.Drawing.Size(244, 246);
            this.ucTouchNumpad1.TabIndex = 3;
            // 
            // FormDecimalInputTouch
            // 
            this.AcceptButton = this.btnDopdop;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(268, 390);
            this.Controls.Add(this.btnDopdop);
            this.Controls.Add(this.txtValue);
            this.Controls.Add(this.ucTouchNumpad1);
            this.Name = "FormDecimalInputTouch";
            this.Text = "FormGetDouble";
            ((System.ComponentModel.ISupportInitialize)(this.txtValue.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.TextEdit txtValue;
        private DevExpress.XtraEditors.SimpleButton btnDopdop;
        private Controls.TouchControls.UcTouchNumpad ucTouchNumpad1;
    }
}