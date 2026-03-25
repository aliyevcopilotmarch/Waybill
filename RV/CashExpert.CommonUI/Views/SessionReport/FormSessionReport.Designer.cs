namespace CashExpert.CommonUI.Views
{
    partial class FormSessionReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormSessionReport));
            this.vGridControl1 = new DevExpress.XtraVerticalGrid.VGridControl();
            this.category = new DevExpress.XtraVerticalGrid.Rows.CategoryRow();
            this.row = new DevExpress.XtraVerticalGrid.Rows.EditorRow();
            this.row1 = new DevExpress.XtraVerticalGrid.Rows.EditorRow();
            this.row9 = new DevExpress.XtraVerticalGrid.Rows.EditorRow();
            this.category1 = new DevExpress.XtraVerticalGrid.Rows.CategoryRow();
            this.row2 = new DevExpress.XtraVerticalGrid.Rows.EditorRow();
            this.row3 = new DevExpress.XtraVerticalGrid.Rows.EditorRow();
            this.category2 = new DevExpress.XtraVerticalGrid.Rows.CategoryRow();
            this.row4 = new DevExpress.XtraVerticalGrid.Rows.EditorRow();
            this.row5 = new DevExpress.XtraVerticalGrid.Rows.EditorRow();
            this.category3 = new DevExpress.XtraVerticalGrid.Rows.CategoryRow();
            this.row7 = new DevExpress.XtraVerticalGrid.Rows.EditorRow();
            this.row6 = new DevExpress.XtraVerticalGrid.Rows.EditorRow();
            this.row8 = new DevExpress.XtraVerticalGrid.Rows.EditorRow();
            this.btnOk = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.vGridControl1)).BeginInit();
            this.SuspendLayout();
            // 
            // vGridControl1
            // 
            this.vGridControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.vGridControl1.Font = new System.Drawing.Font("Tahoma", 10F);
            this.vGridControl1.Location = new System.Drawing.Point(12, 12);
            this.vGridControl1.Name = "vGridControl1";
            this.vGridControl1.OptionsBehavior.Editable = false;
            this.vGridControl1.OptionsView.ShowFocusedFrame = false;
            this.vGridControl1.RecordWidth = 103;
            this.vGridControl1.RowHeaderWidth = 152;
            this.vGridControl1.Rows.AddRange(new DevExpress.XtraVerticalGrid.Rows.BaseRow[] {
            this.category,
            this.category1,
            this.category2,
            this.category3,
            this.row8});
            this.vGridControl1.Size = new System.Drawing.Size(274, 328);
            this.vGridControl1.TabIndex = 0;
            this.vGridControl1.Click += new System.EventHandler(this.vGridControl1_Click);
            // 
            // category
            // 
            this.category.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.category.Appearance.Options.UseFont = true;
            this.category.ChildRows.AddRange(new DevExpress.XtraVerticalGrid.Rows.BaseRow[] {
            this.row,
            this.row1,
            this.row9});
            this.category.Name = "category";
            this.category.Properties.Caption = "გაყიდვის საბუთი";
            // 
            // row
            // 
            this.row.Height = 16;
            this.row.Name = "row";
            this.row.Properties.Caption = "რაოდენობა";
            this.row.Properties.FieldName = "SellingCount";
            // 
            // row1
            // 
            this.row1.Name = "row1";
            this.row1.Properties.Caption = "თანხა";
            this.row1.Properties.FieldName = "SellingSum";
            // 
            // row9
            // 
            this.row9.Name = "row9";
            this.row9.Properties.Caption = "მთლიანი გაყიდვები ბანკის მიერ";
            this.row9.Properties.FieldName = "BankSellingSum";
            // 
            // category1
            // 
            this.category1.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.category1.Appearance.Options.UseFont = true;
            this.category1.ChildRows.AddRange(new DevExpress.XtraVerticalGrid.Rows.BaseRow[] {
            this.row2,
            this.row3});
            this.category1.Name = "category1";
            this.category1.Properties.Caption = "დაბრუნების საბუთი";
            // 
            // row2
            // 
            this.row2.Height = 16;
            this.row2.Name = "row2";
            this.row2.Properties.Caption = "რაოდენობა";
            this.row2.Properties.FieldName = "ReturnCount";
            // 
            // row3
            // 
            this.row3.Name = "row3";
            this.row3.Properties.Caption = "თანხა";
            this.row3.Properties.FieldName = "ReturnSum";
            // 
            // category2
            // 
            this.category2.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.category2.Appearance.Options.UseFont = true;
            this.category2.ChildRows.AddRange(new DevExpress.XtraVerticalGrid.Rows.BaseRow[] {
            this.row4,
            this.row5});
            this.category2.Height = 23;
            this.category2.Name = "category2";
            this.category2.Properties.Caption = "გაუქმებული დოკუმენტები";
            // 
            // row4
            // 
            this.row4.Name = "row4";
            this.row4.Properties.Caption = "რაოდენობა";
            this.row4.Properties.FieldName = "CancelledCount";
            // 
            // row5
            // 
            this.row5.Name = "row5";
            this.row5.Properties.Caption = "თანხა";
            this.row5.Properties.FieldName = "CancelledSum";
            // 
            // category3
            // 
            this.category3.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.category3.Appearance.Options.UseFont = true;
            this.category3.ChildRows.AddRange(new DevExpress.XtraVerticalGrid.Rows.BaseRow[] {
            this.row7,
            this.row6});
            this.category3.Name = "category3";
            this.category3.Properties.Caption = "საბოლოო ანგარიში";
            // 
            // row7
            // 
            this.row7.Name = "row7";
            this.row7.Properties.Caption = "საბუთის რაოდენობა";
            this.row7.Properties.FieldName = "TotalCount";
            // 
            // row6
            // 
            this.row6.Name = "row6";
            this.row6.Properties.Caption = "საბოლოო ფასი";
            this.row6.Properties.FieldName = "TotalDebt";
            // 
            // row8
            // 
            this.row8.Name = "row8";
            this.row8.Properties.Caption = "წაშლილი პროდუქციის რაოდენობა";
            this.row8.Properties.FieldName = "DeletedRowCount";
            // 
            // btnOk
            // 
            this.btnOk.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnOk.Appearance.Font = new System.Drawing.Font("Tahoma", 10F);
            this.btnOk.Appearance.Options.UseFont = true;
            this.btnOk.Location = new System.Drawing.Point(162, 357);
            this.btnOk.Name = "btnOk";
            this.btnOk.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.btnOk.Size = new System.Drawing.Size(75, 23);
            this.btnOk.TabIndex = 1;
            this.btnOk.Text = "თანხმობა";
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // simpleButton1
            // 
            this.simpleButton1.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.simpleButton1.Appearance.Font = new System.Drawing.Font("Tahoma", 10F);
            this.simpleButton1.Appearance.Options.UseFont = true;
            this.simpleButton1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton1.ImageOptions.Image")));
            this.simpleButton1.Location = new System.Drawing.Point(70, 357);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.simpleButton1.Size = new System.Drawing.Size(75, 23);
            this.simpleButton1.TabIndex = 2;
            this.simpleButton1.Text = "დაბეჭდვა";
            this.simpleButton1.Click += new System.EventHandler(this.Print);
            // 
            // FormSessionReport
            // 
            this.AcceptButton = this.btnOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(298, 402);
            this.Controls.Add(this.simpleButton1);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.vGridControl1);
            this.Name = "FormSessionReport";
            this.Text = "სმენის აღრიცხვა";
            ((System.ComponentModel.ISupportInitialize)(this.vGridControl1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraVerticalGrid.VGridControl vGridControl1;
        private DevExpress.XtraVerticalGrid.Rows.EditorRow row;
        private DevExpress.XtraVerticalGrid.Rows.EditorRow row1;
        private DevExpress.XtraVerticalGrid.Rows.EditorRow row2;
        private DevExpress.XtraVerticalGrid.Rows.EditorRow row3;
        private DevExpress.XtraVerticalGrid.Rows.EditorRow row4;
        private DevExpress.XtraVerticalGrid.Rows.EditorRow row5;
        private DevExpress.XtraVerticalGrid.Rows.EditorRow row6;
        private DevExpress.XtraEditors.SimpleButton btnOk;
        private DevExpress.XtraVerticalGrid.Rows.CategoryRow category;
        private DevExpress.XtraVerticalGrid.Rows.CategoryRow category1;
        private DevExpress.XtraVerticalGrid.Rows.CategoryRow category2;
        private DevExpress.XtraVerticalGrid.Rows.CategoryRow category3;
        private DevExpress.XtraVerticalGrid.Rows.EditorRow row7;
        private DevExpress.XtraVerticalGrid.Rows.EditorRow row8;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        private DevExpress.XtraVerticalGrid.Rows.EditorRow row9;
    }
}