using CashExpert.CommonUI.Views.Abstract;
using CashExpert.Core.Domain.Entities;
using System;

namespace CashExpert.CommonUI.Controllers
{
    //Created by Tamerlan Rustambeyli, 5/28/2018 10:40:53 AM
    public class SuspendedInvoiceController : BaseController, IDisposable
    {
        ISuspendedInvoiceView view;
        public SuspendedInvoiceController(ISuspendedInvoiceView view)
        {
            this.view = view;
        }

        public void Dispose()
        {
            view.Dispose();
        }

        public Invoice GetInvoice(int user)
        {
            return view.GetInvoice(DB.InvoiceRepository.GetSuspendedInvoicesAsync(user));
        }
    }
}
