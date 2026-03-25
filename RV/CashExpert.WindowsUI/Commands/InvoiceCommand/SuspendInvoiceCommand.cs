using CashExpert.CommonUI.Controllers;
using CashExpert.Core;
using CashExpert.Core.Domain.Entities;
using CashExpert.WindowsUI.HelpersAndExtensions;

namespace CashExpert.WindowsUI.Commands.InvoiceCommand
{
    //Created by Tamerlan Rustambeyli, 5/14/2018 5:41:55 PM
    public class SuspendInvoiceCommand : InvoiceCommandBase
    {
        CreateInvoiceCommandBase cmd;

        public SuspendInvoiceCommand(CreateInvoiceCommandBase cmd)
        {
            this.cmd = cmd;
        }

        public override bool Execute(Invoice x)
        {
            if (x.Details.Count <= 0) return false;

            User u = null;
            if (!Program.CurrentUser.GetPermission(x.Type).CanSuspend)
                using (AuthenticationController frm = Kernel.DependencyResolver.GetObject(typeof(AuthenticationController)) as AuthenticationController)
                {

                    //Warning("Sizin sənədi gözləməyə almağa hüququnuz yoxdur. Lütfən, səlahiyyəti olan şəxs identifikasiyadan keçsin.");
                    Warning("თქვენ არ გაქვთ უფლება ჩასვათ საბუთი მოლოდინში.გთხოვთ, უფლების მქონე პირმა გაიაროს იდენტიპიკაცია");

                    u = frm.GetUser(Config.SettingsGeneral.AuthenticationMode);
                    if (u == null) return false;
                    if(!u.GetPermission(x.Type).CanSuspend)
                    {
                        Warning("Hüququnuz yoxdur!");
                        return false;
                    }
                }

            //var rs = Question("Sənədi gözləməyə almaq istədiyinizdən əminsiniz?");
            var rs = Question(" ადასტურებთ რომ საბუთი გადაავადოთ?");

           
            if (rs != System.Windows.Forms.DialogResult.Yes) return false;

            LogHelper.WriteLog(LogTypes.Action, $"{x.Barcode} barkodlu {x.Name} sənədi gözləməyə alındı. " + (u != null ? $"{u.Fullname} adlı istifadəçi bu əməliyyata icazə verdi" : ""));
            x.Suspended = true;
            cmd.Execute();
            return true;

        }
    }
}
