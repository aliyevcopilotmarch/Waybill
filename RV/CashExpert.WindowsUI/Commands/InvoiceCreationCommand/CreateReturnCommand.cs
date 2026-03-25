using CashExpert.CommonUI.Controllers;
using CashExpert.Core;
using CashExpert.Core.Domain.Abstract;
using CashExpert.Core.Domain.Entities;
using CashExpert.Core.Factory;
using CashExpert.WindowsUI.HelpersAndExtensions;

namespace CashExpert.WindowsUI.Commands.InvoiceCommand
{
    //Created by Tamerlan Rustambeyli, 5/12/2018 12:23:35 PM
    public class CreateReturnCommand : CreateInvoiceCommandBase
    {
        public CreateReturnCommand(IInvoiceCreationListener x, IUnitOfWork db) : base(x, db)
        {
        }

        public override void Execute()
        {
            User u = null;
            if (!Program.CurrentUser.GetPermission(Core.Domain.Entities.InvoiceTypes.Return).CanCreate)
                using (AuthenticationController frm = Kernel.DependencyResolver.GetObject(typeof(AuthenticationController)) as AuthenticationController)
                {

                    //Warning("Sizin qaytarma sənədi yaratmağa hüququnuz yoxdur. Lütfən, səlahiyyəti olan şəxs identifikasiyadan keçsin.");
                    Warning("თქვენ არ გეძლევათ საბუთის დაბრუნების უფლება.  გთხოვთ, უფლების მქონე პირმა გაიაროს იდენტიპიკაცია");

                    u = frm.GetUser(Config.SettingsGeneral.AuthenticationMode);
                    if (u == null) return;
                    if (!u.GetPermission(Core.Domain.Entities.InvoiceTypes.Return).CanCreate)
                    {
                        Warning("Hüququnuz yoxdur!");
                        return;
                    }
                }

            var inv = new StandartInvoiceFactory().CreateFromType(Core.Domain.Entities.InvoiceTypes.Return, db);
            inv.User = Program.CurrentUser;
            inv.CashMachineID = Config.SettingsGeneral.CashMachineID;
            if(invoiceCreationListener.SetInvoice(inv))
                LogHelper.WriteLog(LogTypes.Action, $"{inv.Barcode} barkodlu qaytarma sənədi yaradıldı. " + (u != null ? $"{u.Fullname} adlı istifadəçi bu əməliyyata icazə verdi" : ""));
        }
    }
}
