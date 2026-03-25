using CashExpert.RemoteViewer.EFModel;
using CashExpert.RemoteViewer.HelpersAndExtensions;
using CashExpert.RemoteViewer.Models;
using DevExpress.Data.Linq;
using System;

namespace CashExpert.RemoteViewer.Controls.Tabs
{
    public partial class UcTabDetails : UcBase
    {
        private const string DetailsGridConfigFileName = "RVAllDetailsConfig.xml";

        public UcTabDetails()
        {
            InitializeComponent();
        }

        public void SetCashServer(CashServer server)
        {
            try
            {
                Wait();              

                Entities db = new Entities(ConnectionStringHelper.GetModelFirstConnectionString(server.ServerAddress, server.Username, server.Password, server.DatabaseName));

                EntityInstantFeedbackSource src = new EntityInstantFeedbackSource(x => x.QueryableSource = db.DetailsViews);
                src.DefaultSorting = "ID DESC";
                src.KeyExpression = "ID";
                gcDet.DataSource = src;
            }
            catch (Exception ex)
            {

            }
            Default();
        }

        private void Loaded(object sender, EventArgs e)
        {
            try
            {
                gvdet.RestoreLayoutFromXml(Program.ConfigurationDirectory + DetailsGridConfigFileName);
            }
            catch { }
        }

        private void SaveLayout(object sender, EventArgs e)
        {
            try
            {
                gvdet.SaveLayoutToXml(Program.ConfigurationDirectory + DetailsGridConfigFileName);
            }
            catch { }
        }
    }
}