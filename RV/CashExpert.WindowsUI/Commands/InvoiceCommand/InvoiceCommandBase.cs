using CashExpert.Core.Domain.Entities;

namespace CashExpert.WindowsUI.Commands.InvoiceCommand
{
    //Created by Tamerlan Rustambeyli, 5/12/2018 2:56:53 PM
    public abstract class InvoiceCommandBase : BaseCommand
    {
        public abstract bool Execute(Invoice invoice);
    }
}
