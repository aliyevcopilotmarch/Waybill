using CashExpert.Core.Domain.Abstract;
using CashExpert.Core.Domain.Entities;
using CashExpert.Core.Factory;

namespace CashExpert.WindowsUI.Commands.InvoiceCommand
{
    //Created by Tamerlan Rustambeyli, 5/12/2018 12:17:54 PM
    public class CreateSellingCommand : CreateInvoiceCommandBase
    {
        public CreateSellingCommand(IInvoiceCreationListener x, IUnitOfWork db) : base(x, db)
        {
        }

        public override void Execute()
        {
            var inv = Create();
            invoiceCreationListener.SetInvoice(inv);
        }
        public void Execute(bool askForPrint)
        {
            var inv = Create();
            invoiceCreationListener.SetInvoice(inv, false, !askForPrint);
        }
        private Invoice Create()
        {
            var inv = new StandartInvoiceFactory().CreateFromType(InvoiceTypes.Selling, db);
            inv.User = Program.CurrentUser;
            inv.CashMachineID = Config.SettingsGeneral.CashMachineID;
            return inv;
        }
    }
}
