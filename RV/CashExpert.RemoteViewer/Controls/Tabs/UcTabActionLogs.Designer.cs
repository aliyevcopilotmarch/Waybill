namespace CashExpert.RemoteViewer.Controls.Tabs
{
    partial class UcTabActionLogs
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
            this.ucExport1 = new CashierRemoteViewer.Controls.UCExport();
            this.gcDet = new DevExpress.XtraGrid.GridControl();
            this.gvdet = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn5 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMessage = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ucTwoDate1 = new CashExpert.RemoteViewer.Controls.UcTwoDate();
            this.linkCopyMessage = new DevExpress.XtraEditors.HyperlinkLabelControl();
            this.ucGridPrinter1 = new CashExpert.CommonUI.Controls.UcGridPrinter();
            ((System.ComponentModel.ISupportInitialize)(this.gcDet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvdet)).BeginInit();
            this.SuspendLayout();
            // 
            // ucExport1
            // 
            this.ucExport1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ucExport1.BackColor = System.Drawing.Color.White;
            this.ucExport1.Location = new System.Drawing.Point(993, 6);
            this.ucExport1.Name = "ucExport1";
            this.ucExport1.Size = new System.Drawing.Size(95, 23);
            this.ucExport1.SourceControl = this.gcDet;
            this.ucExport1.TabIndex = 7;
            // 
            // gcDet
            // 
            this.gcDet.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gcDet.Location = new System.Drawing.Point(3, 38);
            this.gcDet.MainView = this.gvdet;
            this.gcDet.Name = "gcDet";
            this.gcDet.Size = new System.Drawing.Size(1085, 800);
            this.gcDet.TabIndex = 5;
            this.gcDet.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvdet});
            // 
            // gvdet
            // 
            this.gvdet.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn1,
            this.colDate,
            this.gridColumn3,
            this.gridColumn4,
            this.gridColumn5,
            this.colMessage});
            this.gvdet.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.None;
            this.gvdet.GridControl = this.gcDet;

            this.gvdet.GroupSummary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Count, "Message", null, "დათვლა: {0}")});
            //new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Count, "Message", null, "Say: {0}")});
           
        this.gvdet.Name = "gvdet";
            this.gvdet.OptionsBehavior.Editable = false;
            this.gvdet.OptionsFilter.ColumnFilterPopupMode = DevExpress.XtraGrid.Columns.ColumnFilterPopupMode.Classic;
            this.gvdet.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gvdet.OptionsView.EnableAppearanceEvenRow = true;
            this.gvdet.OptionsView.ShowAutoFilterRow = true;
            this.gvdet.OptionsView.ShowFooter = true;
            this.gvdet.ViewCaption = "Sənədin detalları";
            // 
            // gridColumn1
            // 
            this.gridColumn1.Caption = "No";
            this.gridColumn1.FieldName = "ID";
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 0;
            this.gridColumn1.Width = 71;
            // 
            // colDate
            // 

            //this.colDate.Caption = "Tarix";
            this.colDate.Caption = "თარიღი:";

            this.colDate.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
            this.colDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colDate.FieldName = "LogDate";
            this.colDate.Name = "colDate";
            this.colDate.Visible = true;
            this.colDate.VisibleIndex = 1;
            this.colDate.Width = 136;
            // 
            // gridColumn3
            // 
            this.gridColumn3.Caption = "Kassa no";
            this.gridColumn3.FieldName = "CashMachineID";
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.Visible = true;
            this.gridColumn3.VisibleIndex = 2;
            this.gridColumn3.Width = 74;
            // 
            // gridColumn4
            // 
            this.gridColumn4.Caption = "Kassa pc";
            this.gridColumn4.FieldName = "ComputerName";
            this.gridColumn4.Name = "gridColumn4";
            this.gridColumn4.Visible = true;
            this.gridColumn4.VisibleIndex = 3;
            this.gridColumn4.Width = 107;
            // 
            // gridColumn5
            // 

            //this.gridColumn5.Caption = "Kassir";
            this.gridColumn5.Caption = "მოლარე";

            this.gridColumn5.FieldName = "LoggedUserName";
            this.gridColumn5.Name = "gridColumn5";
            this.gridColumn5.Visible = true;
            this.gridColumn5.VisibleIndex = 4;
            this.gridColumn5.Width = 98;
            // 
            // colMessage
            // 
            this.colMessage.Caption = "Mesaj";
            this.colMessage.FieldName = "Message";
            this.colMessage.Name = "colMessage";
            this.colMessage.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Count, "Message", "დათვლა: {0}") });
            //new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Count, "Message", "Say: {0}")});
            this.colMessage.Visible = true;
            this.colMessage.VisibleIndex = 5;
            this.colMessage.Width = 740;
            // 
            // ucTwoDate1
            // 
            this.ucTwoDate1.DateColumn = this.colDate;
            this.ucTwoDate1.Location = new System.Drawing.Point(3, 3);
            this.ucTwoDate1.Name = "ucTwoDate1";
            this.ucTwoDate1.Size = new System.Drawing.Size(553, 29);
            this.ucTwoDate1.SourceControl = this.gvdet;
            this.ucTwoDate1.TabIndex = 6;
            // 
            // linkCopyMessage
            // 
            this.linkCopyMessage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.linkCopyMessage.Location = new System.Drawing.Point(639, 11);
            this.linkCopyMessage.Name = "linkCopyMessage";
            this.linkCopyMessage.Size = new System.Drawing.Size(122, 13);
            this.linkCopyMessage.TabIndex = 8;
            this.linkCopyMessage.Text = "Mesajı klipboarda kopyala";
            this.linkCopyMessage.Click += new System.EventHandler(this.CopyMessage);
            // 
            // ucGridPrinter1
            // 
            this.ucGridPrinter1.Location = new System.Drawing.Point(554, 6);
            this.ucGridPrinter1.Name = "ucGridPrinter1";
            this.ucGridPrinter1.Size = new System.Drawing.Size(79, 23);
            this.ucGridPrinter1.SourceControl = this.gvdet;
            this.ucGridPrinter1.TabIndex = 9;
            // 
            // UcTabActionLogs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.ucGridPrinter1);
            this.Controls.Add(this.linkCopyMessage);
            this.Controls.Add(this.ucExport1);
            this.Controls.Add(this.ucTwoDate1);
            this.Controls.Add(this.gcDet);
            this.Name = "UcTabActionLogs";
            this.Size = new System.Drawing.Size(1091, 838);
            ((System.ComponentModel.ISupportInitialize)(this.gcDet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvdet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private CashierRemoteViewer.Controls.UCExport ucExport1;
        private DevExpress.XtraGrid.GridControl gcDet;
        private DevExpress.XtraGrid.Views.Grid.GridView gvdet;
        private UcTwoDate ucTwoDate1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraGrid.Columns.GridColumn colDate;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn5;
        private DevExpress.XtraGrid.Columns.GridColumn colMessage;
        private DevExpress.XtraEditors.HyperlinkLabelControl linkCopyMessage;
        private CommonUI.Controls.UcGridPrinter ucGridPrinter1;
    }
}
