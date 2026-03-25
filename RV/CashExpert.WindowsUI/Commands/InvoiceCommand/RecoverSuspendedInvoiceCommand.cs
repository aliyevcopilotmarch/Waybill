using CashExpert.CommonUI.Controllers;
using CashExpert.Core;
using CashExpert.Core.Domain.Entities;
using CashExpert.WindowsUI.HelpersAndExtensions;
using System;

namespace CashExpert.WindowsUI.Commands.InvoiceCommand
{
    //Created by Tamerlan Rustambeyli, 5/15/2018 10:23:36 AM
    public class RecoverSuspendedInvoiceCommand : InvoiceCommandBase
    {
        IInvoiceCreationListener cmd;
        public RecoverSuspendedInvoiceCommand(IInvoiceCreationListener cmd)
        {
            this.cmd = cmd ?? throw new ArgumentNullException();
        }

        public override bool Execute(Invoice invoice)
        {
            using (SuspendedInvoiceController frm = Kernel.DependencyResolver.GetObject(typeof(SuspendedInvoiceController)) as SuspendedInvoiceController)
            {
                var inv = frm.GetInvoice(Program.CurrentUser.ID);
                if (inv == null) return false;

                //var rs = Question("Sənədi bərpa etmək istədiyinizdən əminsiniz?");
                var rs = Question("ქსურთ საბუთის აღდგენა?");
                if (rs != System.Windows.Forms.DialogResult.Yes) return false;

                LogHelper.WriteLog(LogTypes.Action, $"{invoice.Barcode} barkodlu  sənəd gözləmədən geri qaytarıldı.");
                inv.Suspended = false;
                cmd.SetInvoice(inv, false);
                return true;
            }
        }
    }
}

