using CashExpert.Core.Domain.Entities;

namespace CashExpert.CommonUI.Views.Abstract
{
    public interface ISessionReportView : IView
    {
        void ShowReport(SessionReport report, User user);
    }
}
