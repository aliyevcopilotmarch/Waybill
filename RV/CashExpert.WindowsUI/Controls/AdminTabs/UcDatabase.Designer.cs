namespace CashExpert.WindowsUI.Controls.AdminTabs
{
    partial class UcDatabase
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
            this.btnDeleteAllInvoices = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            this.SuspendLayout();
            // 
            // btnDeleteAllInvoices
            // 
            this.btnDeleteAllInvoices.Appearance.Font = new System.Drawing.Font("Tahoma", 10F);
            this.btnDeleteAllInvoices.Appearance.Options.UseFont = true;
            this.btnDeleteAllInvoices.Location = new System.Drawing.Point(3, 3);
            this.btnDeleteAllInvoices.Name = "btnDeleteAllInvoices";
            this.btnDeleteAllInvoices.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.btnDeleteAllInvoices.Size = new System.Drawing.Size(341, 32);
            this.btnDeleteAllInvoices.TabIndex = 0;
            this.btnDeleteAllInvoices.Text = "წაშალე მთლიანი საბუთები და ლოგოები";
            this.btnDeleteAllInvoices.Click += new System.EventHandler(this.DeleteAllInvoices);
            // 
            // simpleButton1
            // 
            this.simpleButton1.Appearance.Font = new System.Drawing.Font("Tahoma", 10F);
            this.simpleButton1.Appearance.Options.UseFont = true;
            this.simpleButton1.Location = new System.Drawing.Point(3, 41);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.simpleButton1.Size = new System.Drawing.Size(341, 32);
            this.simpleButton1.TabIndex = 1;
            this.simpleButton1.Text = "წაშალე მთლიანი ბაზა";
            this.simpleButton1.Click += new System.EventHandler(this.simpleButton1_Click);
            // 
            // UcDatabase
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.simpleButton1);
            this.Controls.Add(this.btnDeleteAllInvoices);
            this.Name = "UcDatabase";
            this.Size = new System.Drawing.Size(366, 92);
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton btnDeleteAllInvoices;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
    }
}
