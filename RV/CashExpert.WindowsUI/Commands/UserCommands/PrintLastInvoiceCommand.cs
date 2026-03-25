using CashExpert.CommonUI.Helpers;
using CashExpert.Core.Domain.Abstract;
using CashExpert.WindowsUI.Configuration;
using System.Windows.Forms;

namespace CashExpert.WindowsUI.Commands.UserCommands
{
    //Created by Tamerlan Rustambeyli, 5/22/2018 12:44:56 PM
    public class PrintLastInvoiceCommand : UserCommandBase
    {
        IUnitOfWork db;
        public PrintLastInvoiceCommand(IUnitOfWork db)
        {
            this.db = db;
        }

        public override void Execute()
        {

            //var rs = Question("Sonuncu sənədi yenidən çap etmək istəyirsiniz?");
            var rs = Question("გსურთ ბოლო საბუთის დაბეჭვდა?");

            if (rs != System.Windows.Forms.DialogResult.Yes) return;

            Cursor.Current = Cursors.WaitCursor;
            var inv = db.InvoiceRepository.GetLastInvoice(Program.CurrentUser.ID);
            inv.ReportConfig = ReportSettings.Get().ToPrintConfig();
            Cursor.Current = Cursors.Default;
            inv.Print();
        }
    }
}
