namespace CashExpert.WindowsUI.Controls
{
    partial class UcBonusInfo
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
            DevExpress.XtraEditors.LabelControl labelControl9;
            DevExpress.XtraEditors.LabelControl labelControl8;
            DevExpress.XtraEditors.LabelControl labelControl7;
            DevExpress.XtraEditors.LabelControl labelControl6;
            DevExpress.XtraEditors.LabelControl labelControl5;
            DevExpress.XtraEditors.LabelControl labelControl4;
            this.pnlCustomer = new DevExpress.XtraEditors.GroupControl();
            this.txtCustomerFinalBonus = new DevExpress.XtraEditors.TextEdit();
            this.txtInvoiceBonus = new DevExpress.XtraEditors.TextEdit();
            this.txtInitialBonus = new DevExpress.XtraEditors.TextEdit();
            this.txtCustomerDiscountPercent = new DevExpress.XtraEditors.TextEdit();
            this.txtCustomerCardNumber = new DevExpress.XtraEditors.TextEdit();
            this.txtCustomerName = new DevExpress.XtraEditors.TextEdit();
            labelControl9 = new DevExpress.XtraEditors.LabelControl();
            labelControl8 = new DevExpress.XtraEditors.LabelControl();
            labelControl7 = new DevExpress.XtraEditors.LabelControl();
            labelControl6 = new DevExpress.XtraEditors.LabelControl();
            labelControl5 = new DevExpress.XtraEditors.LabelControl();
            labelControl4 = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.pnlCustomer)).BeginInit();
            this.pnlCustomer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtCustomerFinalBonus.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtInvoiceBonus.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtInitialBonus.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCustomerDiscountPercent.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCustomerCardNumber.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCustomerName.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // labelControl9
            // 
            labelControl9.Appearance.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            labelControl9.Appearance.Options.UseFont = true;
            labelControl9.Location = new System.Drawing.Point(5, 173);
            labelControl9.Name = "labelControl9";
            labelControl9.Size = new System.Drawing.Size(56, 17);
            labelControl9.TabIndex = 10;
            labelControl9.Text = "ბონუსი:";
            // 
            // labelControl8
            // 
            labelControl8.Appearance.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            labelControl8.Appearance.Options.UseFont = true;
            labelControl8.Location = new System.Drawing.Point(0, 148);
            labelControl8.Name = "labelControl8";
            labelControl8.Size = new System.Drawing.Size(150, 17);
            labelControl8.TabIndex = 8;
            labelControl8.Text = "მოპოვებული ბონუსი:";
            // 
            // labelControl7
            // 
            labelControl7.Appearance.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            labelControl7.Appearance.Options.UseFont = true;
            labelControl7.Location = new System.Drawing.Point(5, 125);
            labelControl7.Name = "labelControl7";
            labelControl7.Size = new System.Drawing.Size(137, 17);
            labelControl7.TabIndex = 6;
            labelControl7.Text = "პირველადი ბონისი:";
            // 
            // labelControl6
            // 
            labelControl6.Appearance.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            labelControl6.Appearance.Options.UseFont = true;
            labelControl6.Location = new System.Drawing.Point(0, 95);
            labelControl6.Name = "labelControl6";
            labelControl6.Size = new System.Drawing.Size(172, 17);
            labelControl6.TabIndex = 4;
            labelControl6.Text = "ფასდაკლების პროცენტი:";
            // 
            // labelControl5
            // 
            labelControl5.Appearance.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            labelControl5.Appearance.Options.UseFont = true;
            labelControl5.Location = new System.Drawing.Point(0, 70);
            labelControl5.Name = "labelControl5";
            labelControl5.Size = new System.Drawing.Size(118, 17);
            labelControl5.TabIndex = 2;
            labelControl5.Text = "ბარათის ნომერი:";
            // 
            // labelControl4
            // 
            labelControl4.Appearance.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            labelControl4.Appearance.Options.UseFont = true;
            labelControl4.Location = new System.Drawing.Point(5, 43);
            labelControl4.Name = "labelControl4";
            labelControl4.Size = new System.Drawing.Size(57, 17);
            labelControl4.TabIndex = 0;
            labelControl4.Text = "სახელი:";
            // 
            // pnlCustomer
            // 
            this.pnlCustomer.AppearanceCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlCustomer.AppearanceCaption.Options.UseFont = true;
            this.pnlCustomer.Controls.Add(this.txtCustomerFinalBonus);
            this.pnlCustomer.Controls.Add(labelControl9);
            this.pnlCustomer.Controls.Add(this.txtInvoiceBonus);
            this.pnlCustomer.Controls.Add(labelControl8);
            this.pnlCustomer.Controls.Add(this.txtInitialBonus);
            this.pnlCustomer.Controls.Add(labelControl7);
            this.pnlCustomer.Controls.Add(this.txtCustomerDiscountPercent);
            this.pnlCustomer.Controls.Add(labelControl6);
            this.pnlCustomer.Controls.Add(this.txtCustomerCardNumber);
            this.pnlCustomer.Controls.Add(labelControl5);
            this.pnlCustomer.Controls.Add(this.txtCustomerName);
            this.pnlCustomer.Controls.Add(labelControl4);
            this.pnlCustomer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCustomer.Location = new System.Drawing.Point(0, 0);
            this.pnlCustomer.Name = "pnlCustomer";
            this.pnlCustomer.Size = new System.Drawing.Size(336, 234);
            this.pnlCustomer.TabIndex = 1;
            this.pnlCustomer.Text = "მყიდველი ";
            // 
            // txtCustomerFinalBonus
            // 
            this.txtCustomerFinalBonus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCustomerFinalBonus.EditValue = "";
            this.txtCustomerFinalBonus.Location = new System.Drawing.Point(178, 171);
            this.txtCustomerFinalBonus.Name = "txtCustomerFinalBonus";
            this.txtCustomerFinalBonus.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustomerFinalBonus.Properties.Appearance.Options.UseFont = true;
            this.txtCustomerFinalBonus.Properties.AutoHeight = false;
            this.txtCustomerFinalBonus.Properties.ReadOnly = true;
            this.txtCustomerFinalBonus.Size = new System.Drawing.Size(153, 20);
            this.txtCustomerFinalBonus.TabIndex = 11;
            // 
            // txtInvoiceBonus
            // 
            this.txtInvoiceBonus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtInvoiceBonus.EditValue = "";
            this.txtInvoiceBonus.Location = new System.Drawing.Point(178, 145);
            this.txtInvoiceBonus.Name = "txtInvoiceBonus";
            this.txtInvoiceBonus.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtInvoiceBonus.Properties.Appearance.Options.UseFont = true;
            this.txtInvoiceBonus.Properties.AutoHeight = false;
            this.txtInvoiceBonus.Properties.ReadOnly = true;
            this.txtInvoiceBonus.Size = new System.Drawing.Size(153, 20);
            this.txtInvoiceBonus.TabIndex = 9;
            // 
            // txtInitialBonus
            // 
            this.txtInitialBonus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtInitialBonus.EditValue = "";
            this.txtInitialBonus.Location = new System.Drawing.Point(178, 119);
            this.txtInitialBonus.Name = "txtInitialBonus";
            this.txtInitialBonus.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtInitialBonus.Properties.Appearance.Options.UseFont = true;
            this.txtInitialBonus.Properties.AutoHeight = false;
            this.txtInitialBonus.Properties.ReadOnly = true;
            this.txtInitialBonus.Size = new System.Drawing.Size(153, 20);
            this.txtInitialBonus.TabIndex = 7;
            // 
            // txtCustomerDiscountPercent
            // 
            this.txtCustomerDiscountPercent.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCustomerDiscountPercent.EditValue = "";
            this.txtCustomerDiscountPercent.Location = new System.Drawing.Point(178, 93);
            this.txtCustomerDiscountPercent.Name = "txtCustomerDiscountPercent";
            this.txtCustomerDiscountPercent.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustomerDiscountPercent.Properties.Appearance.Options.UseFont = true;
            this.txtCustomerDiscountPercent.Properties.AutoHeight = false;
            this.txtCustomerDiscountPercent.Properties.ReadOnly = true;
            this.txtCustomerDiscountPercent.Size = new System.Drawing.Size(153, 20);
            this.txtCustomerDiscountPercent.TabIndex = 5;
            // 
            // txtCustomerCardNumber
            // 
            this.txtCustomerCardNumber.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCustomerCardNumber.EditValue = "";
            this.txtCustomerCardNumber.Location = new System.Drawing.Point(124, 67);
            this.txtCustomerCardNumber.Name = "txtCustomerCardNumber";
            this.txtCustomerCardNumber.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustomerCardNumber.Properties.Appearance.Options.UseFont = true;
            this.txtCustomerCardNumber.Properties.AutoHeight = false;
            this.txtCustomerCardNumber.Properties.ReadOnly = true;
            this.txtCustomerCardNumber.Size = new System.Drawing.Size(207, 20);
            this.txtCustomerCardNumber.TabIndex = 3;
            // 
            // txtCustomerName
            // 
            this.txtCustomerName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCustomerName.EditValue = "";
            this.txtCustomerName.Location = new System.Drawing.Point(124, 41);
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustomerName.Properties.Appearance.Options.UseFont = true;
            this.txtCustomerName.Properties.AutoHeight = false;
            this.txtCustomerName.Properties.ReadOnly = true;
            this.txtCustomerName.Size = new System.Drawing.Size(207, 20);
            this.txtCustomerName.TabIndex = 1;
            // 
            // UcBonusInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlCustomer);
            this.Name = "UcBonusInfo";
            this.Size = new System.Drawing.Size(336, 234);
            ((System.ComponentModel.ISupportInitialize)(this.pnlCustomer)).EndInit();
            this.pnlCustomer.ResumeLayout(false);
            this.pnlCustomer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtCustomerFinalBonus.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtInvoiceBonus.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtInitialBonus.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCustomerDiscountPercent.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCustomerCardNumber.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCustomerName.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.GroupControl pnlCustomer;
        private DevExpress.XtraEditors.TextEdit txtCustomerFinalBonus;
        private DevExpress.XtraEditors.TextEdit txtInvoiceBonus;
        private DevExpress.XtraEditors.TextEdit txtInitialBonus;
        private DevExpress.XtraEditors.TextEdit txtCustomerDiscountPercent;
        private DevExpress.XtraEditors.TextEdit txtCustomerCardNumber;
        private DevExpress.XtraEditors.TextEdit txtCustomerName;
    }
}
