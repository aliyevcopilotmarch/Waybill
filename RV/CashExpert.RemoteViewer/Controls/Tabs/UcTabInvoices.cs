using CashExpert.CommonUI.Reporting;
using CashExpert.Core;
using CashExpert.Core.DataAccess.SqlServer;
using CashExpert.Core.Domain.Entities;
using CashExpert.RemoteViewer.EFModel;
using CashExpert.RemoteViewer.Forms;
using CashExpert.RemoteViewer.HelpersAndExtensions;
using CashExpert.RemoteViewer.Models;
using DevExpress.Data.Linq;
using DevExpress.XtraGrid.Views.Grid;
using System;

namespace CashExpert.RemoteViewer.Controls.Tabs
{
    public partial class UcTabInvoices : UcBase
    {
        CashServer current;
        Invoice invoice = null;
        private const string InvoiceGridConfigFileName = "RVInvoiceConfig.xml";
        private const string DetailsGridConfigFileName = "RVDetailsConfig.xml";
        private const string SplitPanelConfigFileName = "RVSplitPanelConfig.xml";

        public UcTabInvoices()
        {
            InitializeComponent();
        }

        public void SetCashServer(CashServer server)
        {
            gvInvs.ClearColumnsFilter();
            current = server;
            UpdateSource();
        }

        private void ChangeOrientation(object sender, EventArgs e)
        {
            splitContainerControl1.Horizontal = !chkIsHorizontal.Checked;
        }
        private void RowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (e.FocusedRowHandle < 0) return;

            ShowDetails(e.FocusedRowHandle);
        }
        private void Print(object sender, EventArgs e)
        {
            if (invoice == null) return;
            Wait();
            IReport report = new StandartInvoiceReport(invoice);
            Default();
            report.ShowPreview();
        }
        private void Loaded(object sender, EventArgs e)
        {
            try
            {
                gvInvs.RestoreLayoutFromXml(Program.ConfigurationDirectory + InvoiceGridConfigFileName);
                gvdet.RestoreLayoutFromXml(Program.ConfigurationDirectory + DetailsGridConfigFileName);

                gvInvs.ActiveFilterString = null;
                gvdet.ActiveFilterString = null;

                chkIsHorizontal.Checked = Config.FirstTabIsHorizontal;
                splitContainerControl1.SplitterPosition = Config.FirstTabSplitterPosition;
            }
            catch { }
        }
        private void SaveLayout(object sender, EventArgs e)
        {
            GridView g = sender as GridView;
            if (g == gvInvs) g.SaveLayoutToXml(Program.ConfigurationDirectory + InvoiceGridConfigFileName);
            else if (g == gvdet) g.SaveLayoutToXml(Program.ConfigurationDirectory + DetailsGridConfigFileName);
        }
        private void RowLoaded(object sender, DevExpress.XtraGrid.Views.Base.RowEventArgs e)
        {
            if (e.RowHandle == 0) 
            ShowDetails(e.RowHandle);
        }

        private async void ShowDetails(int index)
        {
            try
            {
                gvdet.ShowLoadingPanel();
                gcDet.DataSource = null;
                var id = gvInvs.GetRowCellValue(index, colInvId);
                invoice = await Kernel.DB.InvoiceRepository.FindByIdAsync((int)id);
                invoice.Details.ApplyDiscount();

                gcDet.DataSource = invoice.Details;
            }
            catch (Exception ex)
            {
            }

            gvdet.HideLoadingPanel();
        }


        public void SaveLayout()
        {
            Config.FirstTabIsHorizontal = chkIsHorizontal.Checked;
            Config.FirstTabSplitterPosition = splitContainerControl1.SplitterPosition;
            Config.Save();
        }

        private void CancelExport(object sender, EventArgs e)
        {
            if (current == null) return;
            using (FormCancelExportation frm = new FormCancelExportation(current, ucTwoDate1.Date1, ucTwoDate1.Date2))
            {
                if (frm.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    UpdateSource();
            }
        }
        private void UpdateSource()
        {
            try
            {
                Wait();
                gcInvs.DataSource = null;

                invoice = null;
                Entities db = new Entities(ConnectionStringHelper.GetModelFirstConnectionString(current.ServerAddress, current.Username, current.Password, current.DatabaseName));

                EntityInstantFeedbackSource src = new EntityInstantFeedbackSource(x => x.QueryableSource = db.InvoicesViews);
                src.DefaultSorting = "ID DESC";
                src.KeyExpression = "ID";

                gvInvs.ActiveFilterString = "[Exported] = False";
                gcInvs.DataSource = src;
            }
            catch (Exception ex)
            {
                Warning(ex.Message);
            }
            Default();
        }
    }
}
