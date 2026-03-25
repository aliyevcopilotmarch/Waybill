using CashExpert.Core;
using CashExpert.Core.Domain.Entities;
using CashExpert.WindowsUI.Controllers;

namespace CashExpert.WindowsUI.Commands.InvoiceCommand
{
    //Created by Tamerlan Rustambeyli, 5/15/2018 10:56:59 AM
    public class CalculateRemainderCommand : InvoiceCommandBase
    {
        public override bool Execute(Invoice invoice)
        {
            using (RemainderCalculatorController frm = Kernel.DependencyResolver.GetObject(typeof(RemainderCalculatorController)) as RemainderCalculatorController)
            {
                var x = frm.GetPayment(invoice.Result.FinalAmount);
                if (x == null) return false;
                invoice.PaidedAmount = x.CashPayment;
                invoice.CashlessPaidedAmount = x.CashlessPayment;
                return true;
            }
        }
    }
}
