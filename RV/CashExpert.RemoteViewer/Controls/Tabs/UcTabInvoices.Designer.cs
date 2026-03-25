namespace CashExpert.RemoteViewer.Controls.Tabs
{
    partial class UcTabInvoices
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UcTabInvoices));
            this.splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            this.gcInvs = new DevExpress.XtraGrid.GridControl();
            this.gvInvs = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colInvId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn5 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn6 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn7 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn8 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn9 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn10 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn11 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn12 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn13 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn14 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn15 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn16 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn17 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn18 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcDet = new DevExpress.XtraGrid.GridControl();
            this.gvdet = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn19 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn20 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn21 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn22 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn23 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn24 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn25 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn26 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn27 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnPrint = new DevExpress.XtraEditors.SimpleButton();
            this.ucTwoDate1 = new CashExpert.RemoteViewer.Controls.UcTwoDate();
            this.chkIsHorizontal = new DevExpress.XtraEditors.CheckEdit();
            this.linkCancelExport = new DevExpress.XtraEditors.HyperlinkLabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).BeginInit();
            this.splitContainerControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gcInvs)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvInvs)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcDet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvdet)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsHorizontal.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainerControl1
            // 
            this.splitContainerControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerControl1.Horizontal = false;
            this.splitContainerControl1.Location = new System.Drawing.Point(0, 39);
            this.splitContainerControl1.Name = "splitContainerControl1";
            this.splitContainerControl1.Panel1.Controls.Add(this.gcInvs);
            this.splitContainerControl1.Panel1.Text = "Panel1";
            this.splitContainerControl1.Panel2.Controls.Add(this.gcDet);
            this.splitContainerControl1.Panel2.Text = "Panel2";
            this.splitContainerControl1.Size = new System.Drawing.Size(994, 736);
            this.splitContainerControl1.SplitterPosition = 374;
            this.splitContainerControl1.TabIndex = 0;
            this.splitContainerControl1.Text = "splitContainerControl1";
            // 
            // gcInvs
            // 
            this.gcInvs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gcInvs.Location = new System.Drawing.Point(0, 0);
            this.gcInvs.MainView = this.gvInvs;
            this.gcInvs.Name = "gcInvs";
            this.gcInvs.Size = new System.Drawing.Size(994, 374);
            this.gcInvs.TabIndex = 0;
            this.gcInvs.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvInvs});
            // 
            // gvInvs
            // 
            this.gvInvs.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colInvId,
            this.colDate,
            this.gridColumn3,
            this.gridColumn4,
            this.gridColumn5,
            this.gridColumn6,
            this.gridColumn7,
            this.gridColumn8,
            this.gridColumn9,
            this.gridColumn10,
            this.gridColumn11,
            this.gridColumn1,
            this.gridColumn12,
            this.gridColumn13,
            this.gridColumn14,
            this.gridColumn15,
            this.gridColumn16,
            this.gridColumn17,
            this.gridColumn18});
            this.gvInvs.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.None;
            this.gvInvs.GridControl = this.gcInvs;
            this.gvInvs.GroupSummary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Count, "InvoiceName", null, "     საბუთის რაოდენობა: {0}"),
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "TotalIncome", null, "   ჯამი: {0:N2}")});

            //new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Count, "InvoiceName", null, "     Sənəd sayı: {0}"),
            //new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "TotalIncome", null, "   Cəmi məbləğ: {0:N2}")});
            this.gvInvs.Name = "gvInvs";
            this.gvInvs.OptionsBehavior.Editable = false;
            this.gvInvs.OptionsFilter.ColumnFilterPopupMode = DevExpress.XtraGrid.Columns.ColumnFilterPopupMode.Classic;
            this.gvInvs.OptionsFind.FindDelay = 100;
            this.gvInvs.OptionsFind.FindNullPrompt = "Axtarış...";
            this.gvInvs.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gvInvs.OptionsView.ShowAutoFilterRow = true;
            this.gvInvs.OptionsView.ShowFooter = true;
            this.gvInvs.OptionsView.ShowViewCaption = true;

            //this.gvInvs.ViewCaption = "Sənədlər";
            this.gvInvs.ViewCaption = "საბუთები";

            this.gvInvs.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.RowChanged);
            this.gvInvs.RowLoaded += new DevExpress.XtraGrid.Views.Base.RowEventHandler(this.RowLoaded);
            this.gvInvs.Layout += new System.EventHandler(this.SaveLayout);
            // 
            // colInvId
            // 
            this.colInvId.Caption = "ID";
            this.colInvId.FieldName = "ID";
            this.colInvId.Name = "colInvId";
            this.colInvId.Visible = true;
            this.colInvId.VisibleIndex = 0;
            this.colInvId.Width = 52;
            // 
            // colDate
            // 
            this.colDate.Caption = "Sənəd";
            this.colDate.FieldName = "InvoiceName";
            this.colDate.Name = "colDate";

            this.colDate.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Count, "InvoiceName", "დათვლა: {0}")});
            //new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Count, "InvoiceName", "Say: {0}")});

            this.colDate.Visible = true;
            this.colDate.VisibleIndex = 1;
            this.colDate.Width = 81;
            // 
            // gridColumn3
            // 

            //this.gridColumn3.Caption = "Tarixi";
            this.gridColumn3.Caption = "თარიღი";

            this.gridColumn3.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
            this.gridColumn3.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.gridColumn3.FieldName = "CreationDate";
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.Visible = true;
            this.gridColumn3.VisibleIndex = 2;
            this.gridColumn3.Width = 74;
            // 
            // gridColumn4
            // 

            //this.gridColumn4.Caption = "Kassir";
            this.gridColumn4.Caption = "მოლარე";

            this.gridColumn4.FieldName = "UserFullName";
            this.gridColumn4.Name = "gridColumn4";
            this.gridColumn4.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.CheckedList;
            this.gridColumn4.Visible = true;
            this.gridColumn4.VisibleIndex = 3;
            this.gridColumn4.Width = 74;
            // 
            // gridColumn5
            // 
            this.gridColumn5.Caption = "Ləğv";
            this.gridColumn5.FieldName = "Cancelled";
            this.gridColumn5.Name = "gridColumn5";
            this.gridColumn5.Visible = true;
            this.gridColumn5.VisibleIndex = 8;
            this.gridColumn5.Width = 46;
            // 
            // gridColumn6
            // 
            this.gridColumn6.Caption = "Gözləmədədir";
            this.gridColumn6.FieldName = "Suspended";
            this.gridColumn6.Name = "gridColumn6";
            this.gridColumn6.Visible = true;
            this.gridColumn6.VisibleIndex = 9;
            // 
            // gridColumn7
            // 
            this.gridColumn7.Caption = "Tam məbləğ";
            this.gridColumn7.FieldName = "AmountWithoutDiscount";
            this.gridColumn7.Name = "gridColumn7";
            this.gridColumn7.ToolTip = "Sənədin endirimlərdən qabaqkı orijinal məbləği";
            this.gridColumn7.Visible = true;
            this.gridColumn7.VisibleIndex = 11;
            // 
            // gridColumn8
            // 

            //this.gridColumn8.Caption = "Yekun məbləğ";
            this.gridColumn8.Caption = "ჯამი";

            this.gridColumn8.FieldName = "FinalAmount";
            this.gridColumn8.Name = "gridColumn8";
            this.gridColumn8.Visible = true;
            this.gridColumn8.VisibleIndex = 15;
            this.gridColumn8.Width = 74;
            // 
            // gridColumn9
            // 
            this.gridColumn9.Caption = "Manual endirim";
            this.gridColumn9.FieldName = "ManualDiscountPercent";
            this.gridColumn9.Name = "gridColumn9";
            this.gridColumn9.Visible = true;
            this.gridColumn9.VisibleIndex = 12;
            // 
            // gridColumn10
            // 
            this.gridColumn10.Caption = "Məbləğə endirim";
            this.gridColumn10.FieldName = "DiscountForAmount";
            this.gridColumn10.Name = "gridColumn10";
            this.gridColumn10.Visible = true;
            this.gridColumn10.VisibleIndex = 13;
            this.gridColumn10.Width = 90;
            // 
            // gridColumn11
            // 
            this.gridColumn11.Caption = "Müştəri endirimi";
            this.gridColumn11.FieldName = "CustomerDiscount";
            this.gridColumn11.Name = "gridColumn11";
            this.gridColumn11.Visible = true;
            this.gridColumn11.VisibleIndex = 14;
            this.gridColumn11.Width = 83;
            // 
            // gridColumn1
            // 
            this.gridColumn1.Caption = "Ödəniş";
            this.gridColumn1.FieldName = "PaidedAmount";
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 16;
            this.gridColumn1.Width = 56;
            // 
            // gridColumn12
            // 
            this.gridColumn12.Caption = "Eksport";
            this.gridColumn12.FieldName = "Exported";
            this.gridColumn12.Name = "gridColumn12";
            this.gridColumn12.ToolTip = "Sənədin eksport olunub-olunmadığını göstərir";
            this.gridColumn12.Visible = true;
            this.gridColumn12.VisibleIndex = 10;
            this.gridColumn12.Width = 60;
            // 
            // gridColumn13
            // 
            this.gridColumn13.Caption = "Barkodu";
            this.gridColumn13.FieldName = "Barcode";
            this.gridColumn13.Name = "gridColumn13";
            this.gridColumn13.Visible = true;
            this.gridColumn13.VisibleIndex = 17;
            this.gridColumn13.Width = 105;
            // 
            // gridColumn14
            // 
            this.gridColumn14.Caption = "İlkin bonus";
            this.gridColumn14.FieldName = "CustomerInitialBonus";
            this.gridColumn14.Name = "gridColumn14";
            this.gridColumn14.Visible = true;
            this.gridColumn14.VisibleIndex = 5;
            this.gridColumn14.Width = 72;
            // 
            // gridColumn15
            // 

            //this.gridColumn15.Caption = "Müştəri";
            this.gridColumn15.Caption = "მყიდველი ";

            this.gridColumn15.FieldName = "CustomerName";
            this.gridColumn15.Name = "gridColumn15";
            this.gridColumn15.Visible = true;
            this.gridColumn15.VisibleIndex = 4;
            this.gridColumn15.Width = 72;
            // 
            // gridColumn16
            // 
            this.gridColumn16.Caption = "Sənəd bonusu";
            this.gridColumn16.FieldName = "CustomerBonus";
            this.gridColumn16.Name = "gridColumn16";
            this.gridColumn16.Visible = true;
            this.gridColumn16.VisibleIndex = 6;
            this.gridColumn16.Width = 72;
            // 
            // gridColumn17
            // 
            this.gridColumn17.Caption = "Kassa";
            this.gridColumn17.FieldName = "CashMachineID";
            this.gridColumn17.Name = "gridColumn17";
            this.gridColumn17.Visible = true;
            this.gridColumn17.VisibleIndex = 7;
            this.gridColumn17.Width = 72;
            // 
            // gridColumn18
            // 
            this.gridColumn18.Caption = "Qazanc";
            this.gridColumn18.FieldName = "TotalIncome";
            this.gridColumn18.Name = "gridColumn18";
            this.gridColumn18.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "TotalIncome", "Cəm: {0:N2}")});
            this.gridColumn18.Visible = true;
            this.gridColumn18.VisibleIndex = 18;
            this.gridColumn18.Width = 107;
            // 
            // gcDet
            // 
            this.gcDet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gcDet.Location = new System.Drawing.Point(0, 0);
            this.gcDet.MainView = this.gvdet;
            this.gcDet.Name = "gcDet";
            this.gcDet.Size = new System.Drawing.Size(994, 357);
            this.gcDet.TabIndex = 1;
            this.gcDet.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvdet});
            // 
            // gvdet
            // 
            this.gvdet.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn19,
            this.gridColumn20,
            this.gridColumn21,
            this.gridColumn22,
            this.gridColumn23,
            this.gridColumn24,
            this.gridColumn25,
            this.gridColumn26,
            this.gridColumn27});
            this.gvdet.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.None;
            this.gvdet.GridControl = this.gcDet;
            this.gvdet.Name = "gvdet";
            this.gvdet.OptionsBehavior.Editable = false;
            this.gvdet.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gvdet.OptionsView.ShowFooter = true;
            this.gvdet.OptionsView.ShowGroupPanel = false;
            this.gvdet.OptionsView.ShowViewCaption = true;
            this.gvdet.ViewCaption = "Sənədin detalları";
            this.gvdet.Layout += new System.EventHandler(this.SaveLayout);
            // 
            // gridColumn19
            // 
            this.gridColumn19.Caption = "Məhsul";
            this.gridColumn19.FieldName = "Product.Name";
            this.gridColumn19.Name = "gridColumn19";

            this.gridColumn19.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Count, "Product.Name", "დათვლა: {0}") });
            //new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Count, "Product.Name", "Say: {0}")});
            
            this.gridColumn19.Visible = true;
            this.gridColumn19.VisibleIndex = 0;
            this.gridColumn19.Width = 393;
            // 
            // gridColumn20
            // 
            this.gridColumn20.Caption = "Barkodu";
            this.gridColumn20.FieldName = "Product.Barcode";
            this.gridColumn20.Name = "gridColumn20";
            this.gridColumn20.Visible = true;
            this.gridColumn20.VisibleIndex = 1;
            this.gridColumn20.Width = 157;
            // 
            // gridColumn21
            // 
            this.gridColumn21.Caption = "İlkin qiymət";
            this.gridColumn21.DisplayFormat.FormatString = "N2";
            this.gridColumn21.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gridColumn21.FieldName = "Product.Price";
            this.gridColumn21.Name = "gridColumn21";
            this.gridColumn21.Visible = true;
            this.gridColumn21.VisibleIndex = 2;
            this.gridColumn21.Width = 73;
            // 
            // gridColumn22
            // 
            this.gridColumn22.Caption = "Son qiymət";
            this.gridColumn22.DisplayFormat.FormatString = "N2";
            this.gridColumn22.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gridColumn22.FieldName = "SoldPrice";
            this.gridColumn22.Name = "gridColumn22";
            this.gridColumn22.Visible = true;
            this.gridColumn22.VisibleIndex = 3;
            this.gridColumn22.Width = 73;
            // 
            // gridColumn23
            // 

            //this.gridColumn23.Caption = "Miqdar";
            this.gridColumn23.Caption = "რაოდენობა";
            
            this.gridColumn23.DisplayFormat.FormatString = "N3";
            this.gridColumn23.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gridColumn23.FieldName = "Quantity";
            this.gridColumn23.Name = "gridColumn23";
            this.gridColumn23.Visible = true;
            this.gridColumn23.VisibleIndex = 4;
            this.gridColumn23.Width = 73;
            // 
            // gridColumn24
            // 

            //this.gridColumn24.Caption = "Məbləğ";
            this.gridColumn24.Caption = "თანხა";

            this.gridColumn24.DisplayFormat.FormatString = "N2";
            this.gridColumn24.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gridColumn24.FieldName = "Amount";
            this.gridColumn24.Name = "gridColumn24";
            this.gridColumn24.Visible = true;
            this.gridColumn24.VisibleIndex = 5;
            this.gridColumn24.Width = 73;
            // 
            // gridColumn25
            // 
            this.gridColumn25.Caption = "Hədiyyədir";
            this.gridColumn25.FieldName = "IsGift";
            this.gridColumn25.Name = "gridColumn25";
            this.gridColumn25.Visible = true;
            this.gridColumn25.VisibleIndex = 6;
            this.gridColumn25.Width = 73;
            // 
            // gridColumn26
            // 
            this.gridColumn26.Caption = "Silinib";
            this.gridColumn26.FieldName = "IsDeleted";
            this.gridColumn26.Name = "gridColumn26";
            this.gridColumn26.Visible = true;
            this.gridColumn26.VisibleIndex = 7;
            this.gridColumn26.Width = 73;
            // 
            // gridColumn27
            // 

            //this.gridColumn27.Caption = "Endirim %";
            this.gridColumn27.Caption = "ფასდაკლება %";

            this.gridColumn27.DisplayFormat.FormatString = "N2";
            this.gridColumn27.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gridColumn27.FieldName = "TotalDiscountPercent";
            this.gridColumn27.Name = "gridColumn27";
            this.gridColumn27.Visible = true;
            this.gridColumn27.VisibleIndex = 8;
            this.gridColumn27.Width = 90;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.linkCancelExport);
            this.panel1.Controls.Add(this.btnPrint);
            this.panel1.Controls.Add(this.ucTwoDate1);
            this.panel1.Controls.Add(this.chkIsHorizontal);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(994, 39);
            this.panel1.TabIndex = 1;
            // 
            // btnPrint
            // 
            this.btnPrint.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnPrint.ImageOptions.Image")));
            this.btnPrint.Location = new System.Drawing.Point(563, 9);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.btnPrint.Size = new System.Drawing.Size(75, 23);
            this.btnPrint.TabIndex = 2;

            //this.btnPrint.Text = "Çap et";
            this.btnPrint.Text = "დაბეჭდვა";

            this.btnPrint.Click += new System.EventHandler(this.Print);
            // 
            // ucTwoDate1
            // 
            this.ucTwoDate1.DateColumn = this.colDate;
            this.ucTwoDate1.Location = new System.Drawing.Point(4, 6);
            this.ucTwoDate1.Name = "ucTwoDate1";
            this.ucTwoDate1.Size = new System.Drawing.Size(553, 26);
            this.ucTwoDate1.SourceControl = this.gvInvs;
            this.ucTwoDate1.TabIndex = 1;
            // 
            // chkIsHorizontal
            // 
            this.chkIsHorizontal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkIsHorizontal.EditValue = true;
            this.chkIsHorizontal.Location = new System.Drawing.Point(892, 13);
            this.chkIsHorizontal.Name = "chkIsHorizontal";
            this.chkIsHorizontal.Properties.AllowFocused = false;
            this.chkIsHorizontal.Properties.Caption = "Üfüqi vəziyyət";
            this.chkIsHorizontal.Size = new System.Drawing.Size(99, 19);
            this.chkIsHorizontal.TabIndex = 0;
            this.chkIsHorizontal.CheckedChanged += new System.EventHandler(this.ChangeOrientation);
            // 
            // linkCancelExport
            // 
            this.linkCancelExport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.linkCancelExport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.linkCancelExport.Location = new System.Drawing.Point(804, 14);
            this.linkCancelExport.Name = "linkCancelExport";
            this.linkCancelExport.Size = new System.Drawing.Size(78, 13);
            this.linkCancelExport.TabIndex = 3;
            this.linkCancelExport.Text = "Eksportu ləğv et";
            this.linkCancelExport.Click += new System.EventHandler(this.CancelExport);
            // 
            // UcTabInvoices
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitContainerControl1);
            this.Controls.Add(this.panel1);
            this.Name = "UcTabInvoices";
            this.Size = new System.Drawing.Size(994, 775);
            this.Load += new System.EventHandler(this.Loaded);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).EndInit();
            this.splitContainerControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gcInvs)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvInvs)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcDet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvdet)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsHorizontal.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
        private DevExpress.XtraGrid.GridControl gcInvs;
        private DevExpress.XtraGrid.Views.Grid.GridView gvInvs;
        private DevExpress.XtraGrid.GridControl gcDet;
        private DevExpress.XtraGrid.Views.Grid.GridView gvdet;
        private System.Windows.Forms.Panel panel1;
        private DevExpress.XtraEditors.CheckEdit chkIsHorizontal;
        private UcTwoDate ucTwoDate1;
        private DevExpress.XtraGrid.Columns.GridColumn colInvId;
        private DevExpress.XtraGrid.Columns.GridColumn colDate;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn5;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn6;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn7;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn8;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn9;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn10;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn11;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn12;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn13;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn14;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn15;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn16;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn17;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn18;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn19;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn20;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn21;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn22;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn23;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn24;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn25;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn26;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn27;
        private DevExpress.XtraEditors.SimpleButton btnPrint;
        private DevExpress.XtraEditors.HyperlinkLabelControl linkCancelExport;
    }
}
