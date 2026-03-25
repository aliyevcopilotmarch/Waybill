using CashExpert.CommonUI.Controllers;
using CashExpert.Core;
using CashExpert.Core.Domain.Entities;
using CashExpert.WindowsUI.HelpersAndExtensions;

namespace CashExpert.WindowsUI.Commands.RowCommands
{
    //Created by Tamerlan Rustambeyli, 5/14/2018 11:05:43 AM
    public class GiftRowCommand : RowCommandBase
    {
        public override int Execute(InvoiceDetail x)
        {
            if(Program.CurrentUser.GetPermission(x.Invoice.Type).CanGiftRow)
            { 
                return AskAndApply(x, null);
            }

            //Warning("Sizin hədiyyə etməyə hüququnuz yoxdur. Lütfən, səlahiyyəti olan şəxs identifikasiyadan keçsin.");
            Warning("თქვენ არ გაქვთ უფლება აჩუქოთ.გთხოვთ, უფლების მქონე პირმა გაიაროს იდენტიპიკაცია");

            using (AuthenticationController frm = Kernel.DependencyResolver.GetObject(typeof(AuthenticationController)) as AuthenticationController)
            {
                var u = frm.GetUser(Config.SettingsGeneral.AuthenticationMode);
                if (u == null) return -1;
                if (!u.GetPermission(x.Invoice.Type).CanGiftRow)
                {
                    Warning("Hüququnuz yoxdur!");
                    return -1;
                }
                return AskAndApply(x, u);
            }
        }

        private int AskAndApply(InvoiceDetail x, User u)
        {
            //var rs = Question("Sətri hədiyyə etmək istədiyinizdən əminsiniz?");
            var rs = Question("ადასტურებთ რომ ჩუქნით ხაზს?");
            if (rs != System.Windows.Forms.DialogResult.Yes) return -1;
            x.IsDeleted = false;
            x.IsGift = true;

            LogHelper.WriteLog(LogTypes.Action, $"{x.Invoice.Barcode} barkodlu sənəddə {x.Product.Barcode} barkodlu məhsul ({x.Product.Name}) hədiyyə edildi. " + (u != null ? $"{u.Fullname} adlı istifadəçi bu əməliyyata icazə verdi" : ""));
            return GetIndex(x);
        }
    }
}
