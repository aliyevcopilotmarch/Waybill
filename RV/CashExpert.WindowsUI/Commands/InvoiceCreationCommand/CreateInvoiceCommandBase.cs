using CashExpert.Core.Domain.Abstract;
using System;

namespace CashExpert.WindowsUI.Commands.InvoiceCommand
{
    //Created by Tamerlan Rustambeyli, 5/12/2018 12:08:43 PM
    public abstract class CreateInvoiceCommandBase : BaseCommand
    {
        protected IInvoiceCreationListener invoiceCreationListener;
        protected IUnitOfWork db;

        public CreateInvoiceCommandBase(IInvoiceCreationListener invoiceCreationListener, IUnitOfWork db)
        {
            this.invoiceCreationListener = invoiceCreationListener;
            this.db = db;
            if (invoiceCreationListener == null || db == null) throw new ArgumentNullException();
        }

        public abstract void Execute();
    }
}
