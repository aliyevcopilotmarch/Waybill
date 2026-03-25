namespace CashExpert.RemoteViewer.Controls.Tabs
{
    partial class UcTabDetails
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
            this.gcDet = new DevExpress.XtraGrid.GridControl();
            this.gvdet = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colDate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn5 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn6 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn7 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn8 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn9 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn10 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn11 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn12 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn13 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn14 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn15 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn16 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ucTwoDate1 = new CashExpert.RemoteViewer.Controls.UcTwoDate();
            this.ucExport1 = new CashierRemoteViewer.Controls.UCExport();
            this.ucGridPrinter1 = new CashExpert.CommonUI.Controls.UcGridPrinter();
            ((System.ComponentModel.ISupportInitialize)(this.gcDet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvdet)).BeginInit();
            this.SuspendLayout();
            // 
            // gcDet
            // 
            this.gcDet.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gcDet.Location = new System.Drawing.Point(3, 38);
            this.gcDet.MainView = this.gvdet;
            this.gcDet.Name = "gcDet";
            this.gcDet.Size = new System.Drawing.Size(1000, 718);
            this.gcDet.TabIndex = 2;
            this.gcDet.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvdet});
            // 
            // gvdet
            // 
            this.gvdet.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colDate,
            this.gridColumn2,
            this.gridColumn3,
            this.gridColumn4,
            this.gridColumn5,
            this.gridColumn6,
            this.gridColumn7,
            this.gridColumn8,
            this.gridColumn9,
            this.gridColumn10,
            this.gridColumn11,
            this.gridColumn12,
            this.gridColumn13,
            this.gridColumn14,
            this.gridColumn15,
            this.gridColumn16});
            this.gvdet.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.None;
            this.gvdet.GridControl = this.gcDet;
            this.gvdet.GroupSummary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Count, "GoodName", null, "  Məhsul sayı: {0}"),
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Amount", null, "Məbləğin cəmi: {0:N2}")});
            this.gvdet.Name = "gvdet";
            this.gvdet.OptionsBehavior.Editable = false;
            this.gvdet.OptionsFilter.ColumnFilterPopupMode = DevExpress.XtraGrid.Columns.ColumnFilterPopupMode.Classic;
            this.gvdet.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gvdet.OptionsView.EnableAppearanceOddRow = true;
            this.gvdet.OptionsView.ShowAutoFilterRow = true;
            this.gvdet.OptionsView.ShowFooter = true;
            this.gvdet.ViewCaption = "Sənədin detalları";
            this.gvdet.Layout += new System.EventHandler(this.SaveLayout);
            // 
            // colDate
            // 
            this.colDate.Caption = "Sənəd tarixi";
            this.colDate.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
            this.colDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colDate.FieldName = "InvoiceDate";
            this.colDate.Name = "colDate";
            this.colDate.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Count, "InvoiceDate", "დათვლა: {0}")});
            //new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Count, "InvoiceDate", "Say: {0}")});
            this.colDate.Visible = true;
            this.colDate.VisibleIndex = 2;
            this.colDate.Width = 76;
            // 
            // gridColumn2
            // 
            this.gridColumn2.Caption = "Sənəd";
            this.gridColumn2.FieldName = "InvoiceName";
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 1;
            this.gridColumn2.Width = 76;
            // 
            // gridColumn3
            // 

            //this.gridColumn3.Caption = "Müştəri";
            this.gridColumn3.Caption = "მყიდველი ";

            this.gridColumn3.FieldName = "CustomerName";
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.Visible = true;
            this.gridColumn3.VisibleIndex = 3;
            this.gridColumn3.Width = 76;
            // 
            // gridColumn4
            // 

            //this.gridColumn4.Caption = "Kassir";
            this.gridColumn4.Caption = "მოლარე";

            this.gridColumn4.FieldName = "UserFullName";
            this.gridColumn4.Name = "gridColumn4";
            this.gridColumn4.Visible = true;
            this.gridColumn4.VisibleIndex = 4;
            this.gridColumn4.Width = 76;
            // 
            // gridColumn5
            // 
            this.gridColumn5.Caption = "Ləğv olunub";
            this.gridColumn5.FieldName = "InvoiceCancelled";
            this.gridColumn5.Name = "gridColumn5";
            this.gridColumn5.ToolTip = "Məhsulun iştirak etdiyi sənədin ləğv olunub-olunmadığını göstərir";
            this.gridColumn5.Visible = true;
            this.gridColumn5.VisibleIndex = 12;
            this.gridColumn5.Width = 66;
            // 
            // gridColumn6
            // 
            this.gridColumn6.Caption = "Eksport";
            this.gridColumn6.FieldName = "InvoiceExported";
            this.gridColumn6.Name = "gridColumn6";
            this.gridColumn6.ToolTip = "Məhsulun iştirak etdiyi sənədin eksport olunub-olunmadığını göstərir.";
            this.gridColumn6.Visible = true;
            this.gridColumn6.VisibleIndex = 13;
            this.gridColumn6.Width = 54;
            // 
            // gridColumn7
            // 

            //this.gridColumn7.Caption = "Məhsulun adı";
            this.gridColumn7.Caption = "პროდუქტის დასახელება";

            this.gridColumn7.FieldName = "GoodName";
            this.gridColumn7.Name = "gridColumn7";
            this.gridColumn7.Visible = true;
            this.gridColumn7.VisibleIndex = 5;
            this.gridColumn7.Width = 168;
            // 
            // gridColumn8
            // 
            this.gridColumn8.Caption = "Sənəd no";
            this.gridColumn8.FieldName = "InvoiceID";
            this.gridColumn8.Name = "gridColumn8";
            this.gridColumn8.Visible = true;
            this.gridColumn8.VisibleIndex = 0;
            this.gridColumn8.Width = 76;
            // 
            // gridColumn9
            // 

            //this.gridColumn9.Caption = "Barkod";
            this.gridColumn9.Caption = "ბარკოდი";

            this.gridColumn9.FieldName = "Barcode";
            this.gridColumn9.Name = "gridColumn9";
            this.gridColumn9.Visible = true;
            this.gridColumn9.VisibleIndex = 6;
            this.gridColumn9.Width = 125;
            // 
            // gridColumn10
            // 
            this.gridColumn10.Caption = "Orijinal qiymət";
            this.gridColumn10.DisplayFormat.FormatString = "N2";
            this.gridColumn10.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gridColumn10.FieldName = "OriginalPrice";
            this.gridColumn10.Name = "gridColumn10";
            this.gridColumn10.Visible = true;
            this.gridColumn10.VisibleIndex = 7;
            this.gridColumn10.Width = 84;
            // 
            // gridColumn11
            // 
            this.gridColumn11.Caption = "Son qiymət";
            this.gridColumn11.DisplayFormat.FormatString = "N2";
            this.gridColumn11.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gridColumn11.FieldName = "SoldPrice";
            this.gridColumn11.Name = "gridColumn11";
            this.gridColumn11.Visible = true;
            this.gridColumn11.VisibleIndex = 8;
            this.gridColumn11.Width = 70;
            // 
            // gridColumn12
            // 

            //this.gridColumn12.Caption = "Miqdar";
            this.gridColumn12.Caption = "რაოდენობა";

            this.gridColumn12.DisplayFormat.FormatString = "N3";
            this.gridColumn12.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gridColumn12.FieldName = "Quantity";
            this.gridColumn12.Name = "gridColumn12";
            this.gridColumn12.Visible = true;
            this.gridColumn12.VisibleIndex = 9;
            this.gridColumn12.Width = 53;
            // 
            // gridColumn13
            // 

            //this.gridColumn13.Caption = "Məbləğ";
            this.gridColumn13.Caption = "თანხა";

            this.gridColumn13.DisplayFormat.FormatString = "N2";
            this.gridColumn13.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gridColumn13.FieldName = "Amount";
            this.gridColumn13.Name = "gridColumn13";
            this.gridColumn13.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Amount", "Cəm: {0:N2}")});
            this.gridColumn13.Visible = true;
            this.gridColumn13.VisibleIndex = 10;
            this.gridColumn13.Width = 53;
            // 
            // gridColumn14
            // 
            this.gridColumn14.Caption = "Silinib";
            this.gridColumn14.FieldName = "Deleted";
            this.gridColumn14.Name = "gridColumn14";
            this.gridColumn14.Visible = true;
            this.gridColumn14.VisibleIndex = 14;
            this.gridColumn14.Width = 37;
            // 
            // gridColumn15
            // 
            this.gridColumn15.Caption = "Hədiyyədir";
            this.gridColumn15.FieldName = "IsGift";
            this.gridColumn15.Name = "gridColumn15";
            this.gridColumn15.Visible = true;
            this.gridColumn15.VisibleIndex = 15;
            this.gridColumn15.Width = 63;
            // 
            // gridColumn16
            // 

            //this.gridColumn16.Caption = "Endirim %";
            this.gridColumn16.Caption = "ფასდაკლება %";

            this.gridColumn16.FieldName = "TotalDiscountPercent";
            this.gridColumn16.Name = "gridColumn16";
            this.gridColumn16.Visible = true;
            this.gridColumn16.VisibleIndex = 11;
            this.gridColumn16.Width = 73;
            // 
            // ucTwoDate1
            // 
            this.ucTwoDate1.DateColumn = this.colDate;
            this.ucTwoDate1.Location = new System.Drawing.Point(3, 3);
            this.ucTwoDate1.Name = "ucTwoDate1";
            this.ucTwoDate1.Size = new System.Drawing.Size(553, 29);
            this.ucTwoDate1.SourceControl = this.gvdet;
            this.ucTwoDate1.TabIndex = 3;
            // 
            // ucExport1
            // 
            this.ucExport1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ucExport1.BackColor = System.Drawing.Color.White;
            this.ucExport1.Location = new System.Drawing.Point(908, 6);
            this.ucExport1.Name = "ucExport1";
            this.ucExport1.Size = new System.Drawing.Size(95, 23);
            this.ucExport1.SourceControl = this.gcDet;
            this.ucExport1.TabIndex = 4;
            // 
            // ucGridPrinter1
            // 
            this.ucGridPrinter1.Location = new System.Drawing.Point(554, 6);
            this.ucGridPrinter1.Name = "ucGridPrinter1";
            this.ucGridPrinter1.Size = new System.Drawing.Size(79, 23);
            this.ucGridPrinter1.SourceControl = this.gvdet;
            this.ucGridPrinter1.TabIndex = 5;
            // 
            // UcTabDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.ucGridPrinter1);
            this.Controls.Add(this.ucExport1);
            this.Controls.Add(this.ucTwoDate1);
            this.Controls.Add(this.gcDet);
            this.Name = "UcTabDetails";
            this.Size = new System.Drawing.Size(1006, 759);
            this.Load += new System.EventHandler(this.Loaded);
            ((System.ComponentModel.ISupportInitialize)(this.gcDet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvdet)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraGrid.GridControl gcDet;
        private DevExpress.XtraGrid.Views.Grid.GridView gvdet;
        private DevExpress.XtraGrid.Columns.GridColumn colDate;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn5;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn6;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn7;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn8;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn9;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn10;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn11;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn12;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn13;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn14;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn15;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn16;
        private UcTwoDate ucTwoDate1;
        private CashierRemoteViewer.Controls.UCExport ucExport1;
        private CommonUI.Controls.UcGridPrinter ucGridPrinter1;
    }
}
