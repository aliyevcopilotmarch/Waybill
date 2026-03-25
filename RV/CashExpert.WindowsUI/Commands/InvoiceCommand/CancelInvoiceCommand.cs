using CashExpert.CommonUI.Controllers;
using CashExpert.Core;
using CashExpert.Core.Domain.Entities;
using CashExpert.WindowsUI.HelpersAndExtensions;
using System;

namespace CashExpert.WindowsUI.Commands.InvoiceCommand
{
    //Created by Tamerlan Rustambeyli, 5/15/2018 10:37:10 AM
    public class CancelInvoiceCommand : InvoiceCommandBase
    {
        CreateInvoiceCommandBase cmd;
        public CancelInvoiceCommand(CreateInvoiceCommandBase cmd)
        {
            this.cmd = cmd ?? throw new ArgumentNullException();
        }
        public override bool Execute(Invoice x)
        {
            User u = null;
            if (x.Details.Count <= 0) return false;
            if (!Program.CurrentUser.GetPermission(x.Type).CanCancel)
                using (AuthenticationController frm = Kernel.DependencyResolver.GetObject(typeof(AuthenticationController)) as AuthenticationController)
                {
                    //Warning("Sizin sənədi ləğv etməyə hüququnuz yoxdur. Lütfən, səlahiyyəti olan şəxs identifikasiyadan keçsin.");
                    Warning("თქვენ დოკუმენტის გაუქმების უფლება არ გაქვთ . გთხოვთ, უფლების მქონე პირმა გაიაროს იდენტიპიკავია");

                    u = frm.GetUser(Config.SettingsGeneral.AuthenticationMode);
                    if (u == null) return false;
                    if (!u.GetPermission(x.Type).CanCancel)
                    {
                        Warning("Hüququnuz yoxdur!");
                        return false;
                    }
                }
            //var rs = Question("Sənədi ləğv etmək istədiyinizdən əminsiniz?");
            var rs = Question("დარწმუნებული ხართ, რომ გსურთ საბუთის გაუქმება ?"); 
            if (rs != System.Windows.Forms.DialogResult.Yes) return false;

            LogHelper.WriteLog(LogTypes.Action, $"{x.Barcode} barkodlu {x.Name} sənəd ləğv olundu. " + (u != null ? $"{u.Fullname} adlı istifadəçi bu əməliyyata icazə verdi" : ""));

            x.Cancelled = true;
            cmd.Execute();
            return true;
        }
    }
}
