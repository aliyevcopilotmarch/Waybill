using CashExpert.CommonUI.Controllers;
using CashExpert.Core;
using CashExpert.Core.Domain.Entities;
using CashExpert.WindowsUI.HelpersAndExtensions;

namespace CashExpert.WindowsUI.Commands.RowCommands
{
    //Created by Tamerlan Rustambeyli, 5/14/2018 11:11:05 AM
    public class RemoveProductCommand : RowCommandBase
    {
        public override int Execute(InvoiceDetail x)
        {
            if (Program.CurrentUser.GetPermission(x.Invoice.Type).CanCancel)
            {
                return AskAndApply(x, null);
            }

            //Warning("Sizin sətir silməyə hüququnuz yoxdur. Lütfən, səlahiyyəti olan şəxs identifikasiyadan keçsin.");
            Warning("თქვენ არ გაქვთ უფლება, რომ წაშალოთ ხაზი. გთხოვთ,  უფლების მქონე პირმა გაიაროს იდენტიპიკაცია");
            using (AuthenticationController auth = Kernel.DependencyResolver.GetObject(typeof(AuthenticationController)) as AuthenticationController)
            {
                var u = auth.GetUser(Config.SettingsGeneral.AuthenticationMode);
                if (u == null) return -1;
                if (!u.GetPermission(x.Invoice.Type).CanCancel)
                {
                    Warning("Hüququnuz yoxdur!");
                    return -1;
                }
                return AskAndApply(x, u);
            }
        }

        private int AskAndApply(InvoiceDetail x, User u)
        {
            //var rs = Question("Sətri silmək istədiyinizdən əminsiniz?");
            var rs = Question("ადასტურებთ რომ გსურთ წაშალოთ ხაზი ?"); 
            if (rs != System.Windows.Forms.DialogResult.Yes) return -1;
            x.IsGift = false;
            x.IsDeleted = true;

            LogHelper.WriteLog(LogTypes.Action, $"{x.Invoice.Barcode} barkodlu sənəddə {x.Product.Barcode} barkodlu məhsulun ({x.Product.Name}) sənəddən silindi. " + (u != null ? $"{u.Fullname} adlı istifadəçi bu əməliyyata icazə verdi" : ""));
            return GetIndex(x);
        }
    }
}
