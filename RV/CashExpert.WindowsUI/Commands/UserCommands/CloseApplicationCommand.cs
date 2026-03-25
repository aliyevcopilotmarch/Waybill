using CashExpert.Core.Domain.Entities;
using CashExpert.WindowsUI.Commands.InvoiceCommand;
using CashExpert.WindowsUI.Controllers;
using System.Windows.Forms;

namespace CashExpert.WindowsUI.Commands.UserCommands
{
    //Created by Tamerlan Rustambeyli, 5/21/2018 6:04:40 PM
    public class CloseApplicationCommand : UserCommandBase
    {
        IInvoiceCreationListener listener;
        InvoiceController controller;

        public CloseApplicationCommand(IInvoiceCreationListener listener)
        {
            this.listener = listener;
            this.controller = (InvoiceController)listener;
        }

        public override void Execute()
        {
            int count = controller.GetAwaitingInvoiceCount();
            if (count > 0)
            {
                Info($"{count} sayda sənəd gözləmədədir. Lütfən, öncə sənədləri bərpa edin.");
                return;
            }

            //var rs = Question("Proqramı bağlamaq istədiyinizdən əminsiniz?");
            var rs = Question("დარწმუნებული ხართ, რომ გსურთ პროგრამის დახურვა");

            if (rs != System.Windows.Forms.DialogResult.Yes) return;

            if (listener.SetInvoice(new Selling()))
                Application.Exit();
        }
    }
}
