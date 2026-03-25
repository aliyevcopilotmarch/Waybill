using CashExpert.RemoteViewer.EFModel;
using CashExpert.RemoteViewer.HelpersAndExtensions;
using CashExpert.RemoteViewer.Models;
using DevExpress.Data.Linq;
using System;
using System.Windows.Forms;

namespace CashExpert.RemoteViewer.Controls.Tabs
{
    public partial class UcTabActionLogs : UcBase
    {
        public UcTabActionLogs()
        {
            InitializeComponent();
        }

        public void SetCashServer(CashServer server)
        {
            try
            {
                Wait();

                Entities db = new Entities(ConnectionStringHelper.GetModelFirstConnectionString(server.ServerAddress, server.Username, server.Password, server.DatabaseName));

                EntityInstantFeedbackSource src = new EntityInstantFeedbackSource(x => x.QueryableSource = db.Logs);
                src.DefaultSorting = "ID DESC";
                src.KeyExpression = "ID";
                gcDet.DataSource = src;
            }
            catch (Exception ex)
            {

            }
            Default();
        }

        private void CopyMessage(object sender, EventArgs e)
        {
            try
            {
                if (gvdet.FocusedRowHandle < 0) return;

                string msg = gvdet.GetRowCellValue(gvdet.FocusedRowHandle, colMessage).ToString();
                Clipboard.SetText(msg);
            }
            catch { }
        }
    }
}
