using CashExpert.CommonUI.Controllers;
using CashExpert.Core;
using CashExpert.Core.Domain.Entities;
using CashExpert.WindowsUI.HelpersAndExtensions;

namespace CashExpert.WindowsUI.Commands.RowCommands
{
    //Created by Tamerlan Rustambeyli, 5/14/2018 11:28:52 AM
    public class ChangePriceCommand : RowCommandBase
    {
        public override int Execute(InvoiceDetail x)
        {
            User u = null;
            if (!Program.CurrentUser.GetPermission(x.Invoice.Type).CanChangePrice)
            {

                //Warning("Sizin qiymət dəyişməyə hüququnuz yoxdur. Lütfən, səlahiyyəti olan şəxs identifikasiyadan keçsin.");
                Warning("თქვენ არ გაქვთ ფასის შეცვლის უფლება. გთხოვთ,  უფლების მქონე პირმა გაიაროს იდენტიპიკაცია");

                using (AuthenticationController frm = Kernel.DependencyResolver.GetObject(typeof(AuthenticationController)) as AuthenticationController)
                {
                    u = frm.GetUser(Config.SettingsGeneral.AuthenticationMode);
                    if (u == null) return -1;
                    if (!u.GetPermission(x.Invoice.Type).CanDecreaseQuantity)
                    {
                        Warning("Hüququnuz yoxdur!");
                        return -1;
                    }
                }
            }

            using (DecimalInputController frm = Kernel.DependencyResolver.GetObject(typeof(DecimalInputController)) as DecimalInputController)
            {
                //var p = frm.ShowView(2, x.Product.Price, "Qiyməti daxil edin");
                var p = frm.ShowView(2, x.Product.Price, "ფასის ჩაწერა");

                
                if (p == null) return -1;
                return AskAndApply(x, p.Value, u);
            }

        }

        private int AskAndApply(InvoiceDetail x, decimal pr, User u)
        {
            //var rs = Question("Qiyməti dəyişmək istədiyinizdən əminsiniz?");
            var rs = Question("ადასთურებთ ფასის ცვლილებას?");

            if (rs != System.Windows.Forms.DialogResult.Yes) return -1;

            LogHelper.WriteLog(LogTypes.Action, $"{x.Invoice.Barcode} barkodlu sənəddə {x.Product.Barcode} barkodlu məhsulun ({x.Product.Name}) qiyməti {x.Product.Price} -dən {pr} -a dəyişdirildi. " + (u != null ? $"{u.Fullname} adlı istifadəçi bu əməliyyata icazə verdi" : ""));
            x.Product.Price = pr;
            return GetIndex(x);
        }
    }
}
