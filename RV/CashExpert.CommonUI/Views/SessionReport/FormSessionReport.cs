using CashExpert.CommonUI.Reporting;
using CashExpert.CommonUI.Views.Abstract;
using CashExpert.CommonUI.Views.Shared;
using CashExpert.Core.Domain.Entities;
using System;

namespace CashExpert.CommonUI.Views
{
    public partial class FormSessionReport : ToolView, ISessionReportView
    {
        User user;
        SessionReport report = null;
        public FormSessionReport()
        {
            InitializeComponent();           
        }

        public event ViewClosedEventHandler ViewClosed;

        public void CloseView()
        {
            Close();
        }

        public void ShowReport(SessionReport report, User user)
        {
            this.user = user;
            this.report = report;
            vGridControl1.DataSource = new[] { report };
            ShowDialog();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Print(object sender, EventArgs e)
        {
            if (report == null) return;
            ZReport x = new ZReport(report, user);
            x.PrintDirectly();
        }

        private void vGridControl1_Click(object sender, EventArgs e)
        {

        }
    }
}
