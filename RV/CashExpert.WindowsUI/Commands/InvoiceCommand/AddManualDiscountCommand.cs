using CashExpert.CommonUI.Controllers;
using CashExpert.Core;
using CashExpert.Core.Domain.Entities;
using CashExpert.WindowsUI.HelpersAndExtensions;

namespace CashExpert.WindowsUI.Commands.InvoiceCommand
{
    //Created by Tamerlan Rustambeyli, 5/15/2018 11:56:21 AM
    public class AddManualDiscountCommand : InvoiceCommandBase
    {
        public override bool Execute(Invoice x)
        {
            User u = null;
            if (!Program.CurrentUser.GetPermission(x.Type).CanApplyManualDiscount)
                using (AuthenticationController frm = Kernel.DependencyResolver.GetObject(typeof(AuthenticationController)) as AuthenticationController) 
                {

                    //Warning("Sizin sənədə əl ilə endirim verməyə hüququnuz yoxdur. Lütfən, səlahiyyəti olan şəxs identifikasiyadan keçsin.");
                    Warning("თქვენ გეკრძალებათ მექანიკურათ ფასდაკლების გატარება.გთხოვთ,  უფლების მქონე პირმა გაიაროს იდენტიპიკაცია");


                    u = frm.GetUser(Config.SettingsGeneral.AuthenticationMode);
                    if (u == null) return false;
                    if (!u.GetPermission(x.Type).CanApplyManualDiscount)
                    {
                        Warning("Hüququnuz yoxdur!");
                        return false;
                    }
                }
            using (DecimalInputController frm = Kernel.DependencyResolver.GetObject(typeof(DecimalInputController)) as DecimalInputController)
            {

                //var dc = frm.ShowView(0, x.ManualDiscountPercent, "Endirim faizini daxil edin", 0, 100);
                var dc = frm.ShowView(0, x.ManualDiscountPercent, "ფასდაკლების პროცენტის დამატება", 0, 100);
                
               
                if (dc == null || dc < 0 || dc > 100) return false;
                x.ManualDiscountPercent = dc.Value;

                LogHelper.WriteLog(LogTypes.Action, $"{x.Barcode} barkodlu {x.Name} sənədinə {dc.Value}% endirim daxil edildi. " + (u != null ? $"{u.Fullname} adlı istifadəçi bu əməliyyata icazə verdi" : ""));

                return true;
            }
        }
    }
}

