using CashExpert.CommonUI.Forms;
using CashExpert.Core;
using CashExpert.Core.DataAccess.SqlServer;
using System.Windows.Forms;

namespace CashExpert.RemoteViewer.Forms
{
    public partial class FormMain : FormBase
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void ServerChanged(Models.CashServer server)
        {
            Kernel.DB = new SqlUnitOfWork(server.GetConnectionString());
            ucTabInvoices1.SetCashServer(server);
            ucTabDetails1.SetCashServer(server);
            ucTabActionLogs1.SetCashServer(server);
        }

        private void FormIsClosed(object sender, FormClosedEventArgs e)
        {
            ucTabInvoices1.SaveLayout();
        }
    }
}
