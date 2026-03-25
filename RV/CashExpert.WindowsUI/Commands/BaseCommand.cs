using CashExpert.WindowsUI.Configuration;
using DevExpress.XtraEditors;
using System.Windows.Forms;

namespace CashExpert.WindowsUI.Commands
{
    //Created by Tamerlan Rustambeyli, 5/14/2018 10:49:25 AM
    public abstract class BaseCommand
    {
        //protected void Warning(string text, string caption = "Xəbərdarlıq")
        protected void Warning(string text, string caption = "გაბრთხილება")
        {
            XtraMessageBox.Show(text, caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }
        protected void Info(string text, string caption = "İnfo")
        {
            XtraMessageBox.Show(text, caption, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        //protected DialogResult Question(string message, string caption = "Sual")   
        protected DialogResult Question(string message, string caption = "კითხვა")
        {
            return XtraMessageBox.Show(message, caption, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
        }

        protected Settings Config { get { return Settings.Get(); } }
    }
}
