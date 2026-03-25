using CashExpert.Core.Domain.Entities;

namespace CashExpert.WindowsUI.Commands.InvoiceCommand
{
    //Created by Tamerlan Rustambeyli, 5/12/2018 12:10:11 PM
    public interface IInvoiceCreationListener
    {
        bool SetInvoice(Invoice invoice, bool keepType = false, bool printWithoutAsking = false);
    }
}
