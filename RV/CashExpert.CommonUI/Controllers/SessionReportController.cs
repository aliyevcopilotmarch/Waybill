using CashExpert.CommonUI.Views.Abstract;
using CashExpert.Core.Domain.Entities;
using System;

namespace CashExpert.CommonUI.Controllers
{
    //Created by Tamerlan Rustambeyli, 7/24/2018 9:49:22 PM
    public class SessionReportController : BaseController, IDisposable
    {
        ISessionReportView view;
        public SessionReportController(ISessionReportView view)
        {
            this.view = view;
        }

        public void Dispose()
        {
            view.Dispose();
        }

        public void ShowReport(User user)
        {
            view.ShowReport(DB.InvoiceRepository.GetSessionReportAsync(user.ID).Result, user);
        }
    }
}
