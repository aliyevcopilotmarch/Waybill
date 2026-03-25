using CashExpert.Core.Domain.Entities;

namespace CashExpert.WindowsUI.Commands.RowCommands
{
    //Created by Tamerlan Rustambeyli, 5/11/2018 5:25:22 PM
    public abstract class RowCommandBase : BaseCommand
    {
        public abstract int Execute(InvoiceDetail detail);
        protected int GetIndex(InvoiceDetail det)
        {
            for (int i = 0; i < det.Invoice.Details.Count; i++)
            {
                if (det.Product.ID == det.Invoice.Details[i].Product.ID)
                    return i;
            }
            return -1;
        }
    }
}
