using CashExpert.CommonUI.Reporting;
using CashExpert.Core.Domain.Entities;

namespace CashExpert.CommonUI.Helpers
{
    //Created by Tamerlan Rustambeyli, 5/22/2018 11:53:07 AM
    public static class InvoiceExtensions
    {
        public static void Print(this Invoice inv)
        {
            IReport report = new StandartInvoiceReport(inv);
            if (inv.ReportConfig.PrintDirectly) report.PrintDirectly();
            else report.ShowPreview();
        }
    }
}
