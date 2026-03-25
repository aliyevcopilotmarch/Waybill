using CashExpert.CommonUI.Controllers;
using CashExpert.CommonUI.Forms;
using CashExpert.Core;
using CashExpert.Core.Domain.Entities;
using CashExpert.Core.ExtensionsAndHelpers;
using CashExpert.WindowsUI.HelpersAndExtensions;

namespace CashExpert.WindowsUI.Commands.RowCommands
{
    //Created by Tamerlan Rustambeyli, 5/14/2018 10:38:01 AM
    public class ChangeQuantityCommand : RowCommandBase
    {
        public override int Execute(InvoiceDetail x)
        {
            using (DecimalInputController frm = Kernel.DependencyResolver.GetObject(typeof(DecimalInputController)) as DecimalInputController)
            {
                //var q = frm.ShowView(x.Product.IsWeight() ? 3 : 0, x.Quantity, "Miqdar daxil edin");
                var q = frm.ShowView(x.Product.IsWeight() ? 3 : 0, x.Quantity, "რაოდენობის დამატება");

                if (q == null) return -1;

                if (q >= x.Quantity || Program.CurrentUser.GetPermission(x.Invoice.Type).CanDecreaseQuantity) 
                {
                    x.Quantity = q.Value;
                    return GetIndex(x);
                }

                //Warning("Sizin miqdarı azaltmağa hüququnuz yoxdur. Lütfən, səlahiyyəti olan şəxs identifikasiyadan keçsin.");
                Warning("თქვენ რაოდენობის შემცირების უფლება არ გაქვთ.  გთხოვთ, უფლების მქონე პირმა გაიაროს იდენტიპიკაცია");

                using (AuthenticationController auth =Kernel.DependencyResolver.GetObject(typeof(AuthenticationController)) as AuthenticationController)
                {
                    var u = auth.GetUser(Config.SettingsGeneral.AuthenticationMode);
                    if (u == null) return -1;
                    if (!u.GetPermission(x.Invoice.Type).CanDecreaseQuantity)
                    {
                        Warning("Hüququnuz yoxdur!");
                        return -1;
                    }

                    if (q.Value < x.Quantity)
                        LogHelper.WriteLog(LogTypes.Action, $"{x.Invoice.Barcode} barkodlu sənəddə {x.Product.Barcode} barkodlu məhsulun ({x.Product.Name}) miqdarı {x.Quantity} -dan {q} -a azaldıldı. " + (u != null ? $"{u.Fullname} adlı istifadəçi bu əməliyyata icazə verdi" : ""));
                    x.Quantity = q.Value;
                    return GetIndex(x);
                }
            }
        }
    }
}
