using CashExpert.CommonUI.Controllers;
using CashExpert.Core;
using CashExpert.Core.Domain.Entities;
using CashExpert.Core.ExtensionsAndHelpers;

namespace CashExpert.WindowsUI.Commands.InvoiceCommand
{
    //Created by Tamerlan Rustambeyli, 5/14/2018 3:25:30 PM
    public class AddShortcutProductCommand : InvoiceCommandBase
    {
        public override bool Execute(Invoice invoice)
        {
            using (FastGoodSelectionController frm = Kernel.DependencyResolver.GetObject(typeof(FastGoodSelectionController)) as FastGoodSelectionController)
            {
                var p = frm.GetProduct();
                if (p == null) return false;
                var det = InvoiceDetail.Create(invoice, p);
                det.Quantity = 1;
                if (Config.SettingsGeneral.AskQuantityOnFastSelection)
                {
                    using (DecimalInputController xxx = Kernel.DependencyResolver.GetObject(typeof(DecimalInputController)) as DecimalInputController)
                    {
                        //var q = xxx.ShowView(p.IsWeight() ? 3 : 0, 1, "Miqdar daxil edin", 1, 99999);
                        var q = xxx.ShowView(p.IsWeight() ? 3 : 0, 1, "რაოდენობის დამატება", 1, 99999);

                        if (q == null) return false;
                        det.Quantity = q.Value;
                    }
                }
                invoice.Details.Add(det);
                return true;
            }
        }
    }
}
