using CashExpert.CommonUI.Controllers;
using CashExpert.Core;
using CashExpert.Core.Domain.Abstract;
using CashExpert.Core.Domain.Entities;
using CashExpert.WindowsUI.Commands.InvoiceCommand;
using CashExpert.WindowsUI.Tax;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CashExpert.WindowsUI.Commands.InvoiceCreationCommand
{
    public class CreateCloseShiftCommand : CreateInvoiceCommandBase
    {
        public CreateCloseShiftCommand(IInvoiceCreationListener x, IUnitOfWork db) : base(x, db)
        {
        }

        public override void Execute()
        {
            try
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
                TaxManager manager = new TaxManager();
                manager.Operations.ZReport();
            }
            catch
            {

            }
           
        }
    }
}
