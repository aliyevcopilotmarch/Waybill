using CashExpert.CommonUI.Controls.Grid;

namespace CashExpert.CommonUI.Views
{
    partial class FormProductList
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
            this.gridControl1 = new CashExpert.CommonUI.Controls.Grid.XGridControl();
            this.gx = new CashExpert.CommonUI.Controls.Grid.XGridView();
            this.colGoodName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colBarcode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.btnCancel = new DevExpress.XtraEditors.SimpleButton();
            this.btnOk = new DevExpress.XtraEditors.SimpleButton();
            this.radioGroup1 = new DevExpress.XtraEditors.RadioGroup();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gx)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioGroup1.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // gridControl1
            // 
            this.gridControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridControl1.Font = new System.Drawing.Font("Times New Roman", 10F);
            this.gridControl1.Location = new System.Drawing.Point(12, 12);
            this.gridControl1.MainView = this.gx;
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.Size = new System.Drawing.Size(716, 480);
            this.gridControl1.TabIndex = 0;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gx});
            // 
            // gx
            // 
            this.gx.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colGoodName,
            this.colBarcode,
            this.gridColumn3,
            this.gridColumn4});
            this.gx.FindPanelFilterCondition = DevExpress.Data.Filtering.FilterCondition.Contains;
            this.gx.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.None;
            this.gx.GridControl = this.gridControl1;
            this.gx.Name = "gx";
            this.gx.OptionsBehavior.Editable = false;
            this.gx.OptionsFind.AlwaysVisible = true;
            this.gx.OptionsFind.FindDelay = 300;
            this.gx.OptionsFind.FindFilterColumns = "Name;Barcode";
            this.gx.OptionsFind.FindMode = DevExpress.XtraEditors.FindMode.Always;
            this.gx.OptionsFind.FindNullPrompt = "ძებნა ...";
            this.gx.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gx.OptionsView.ShowFilterPanelMode = DevExpress.XtraGrid.Views.Base.ShowFilterPanelMode.Never;
            this.gx.OptionsView.ShowFooter = true;
            this.gx.OptionsView.ShowGroupPanel = false;
            this.gx.SimpleSearch = true;
            // 
            // colGoodName
            // 
            this.colGoodName.Caption = "პროდუქტის დასახელება";
            this.colGoodName.FieldName = "Name";
            this.colGoodName.Name = "colGoodName";
            this.colGoodName.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Count, "Name", "დათვლა: {0}")});
            this.colGoodName.Visible = true;
            this.colGoodName.VisibleIndex = 0;
            this.colGoodName.Width = 433;
            // 
            // colBarcode
            // 
            this.colBarcode.Caption = "ბარკოდი";
            this.colBarcode.FieldName = "Barcode";
            this.colBarcode.Name = "colBarcode";
            this.colBarcode.OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.BeginsWith;
            this.colBarcode.Visible = true;
            this.colBarcode.VisibleIndex = 1;
            this.colBarcode.Width = 152;
            // 
            // gridColumn3
            // 
            this.gridColumn3.Caption = "ფასი";
            this.gridColumn3.FieldName = "Price";
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.OptionsFilter.AllowAutoFilter = false;
            this.gridColumn3.OptionsFilter.AllowFilter = false;
            this.gridColumn3.Visible = true;
            this.gridColumn3.VisibleIndex = 2;
            this.gridColumn3.Width = 96;
            // 
            // gridColumn4
            // 
            this.gridColumn4.Caption = "ფასდაკლება";
            this.gridColumn4.FieldName = "DiscountPercent";
            this.gridColumn4.Name = "gridColumn4";
            this.gridColumn4.OptionsFilter.AllowAutoFilter = false;
            this.gridColumn4.OptionsFilter.AllowFilter = false;
            this.gridColumn4.Visible = true;
            this.gridColumn4.VisibleIndex = 3;
            this.gridColumn4.Width = 100;
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(572, 500);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "გაუქმება";
            this.btnCancel.Click += new System.EventHandler(this.ButtonsClick);
            // 
            // btnOk
            // 
            this.btnOk.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOk.Location = new System.Drawing.Point(653, 500);
            this.btnOk.Name = "btnOk";
            this.btnOk.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.btnOk.Size = new System.Drawing.Size(75, 23);
            this.btnOk.TabIndex = 2;
            this.btnOk.Text = "თანხმობა";
            this.btnOk.Click += new System.EventHandler(this.ButtonsClick);
            // 
            // radioGroup1
            // 
            this.radioGroup1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.radioGroup1.Location = new System.Drawing.Point(12, 498);
            this.radioGroup1.Name = "radioGroup1";
            this.radioGroup1.Properties.AllowFocused = false;
            this.radioGroup1.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
            new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "დასახელების მიხედვით ძებნა (F1)"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "ბარკოდის მიხედვით ძებნა (F2)")});
            this.radioGroup1.Size = new System.Drawing.Size(521, 25);
            this.radioGroup1.TabIndex = 3;
            this.radioGroup1.SelectedIndexChanged += new System.EventHandler(this.FocusFilterColumn);
            // 
            // FormProductList
            // 
            this.AcceptButton = this.btnOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(740, 535);
            this.Controls.Add(this.radioGroup1);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.gridControl1);
            this.Name = "FormProductList";
            this.Text = "პროდუქტები";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FormIsClosed);
            this.Load += new System.EventHandler(this.Loaded);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.KeyPressed);
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gx)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioGroup1.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private DevExpress.XtraGrid.Columns.GridColumn colGoodName;
        private DevExpress.XtraGrid.Columns.GridColumn colBarcode;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraEditors.SimpleButton btnCancel;
        private DevExpress.XtraEditors.SimpleButton btnOk;
        private XGridControl gridControl1;
        private XGridView gx;
        private DevExpress.XtraEditors.RadioGroup radioGroup1;
    }
}