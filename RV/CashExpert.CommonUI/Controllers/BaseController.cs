using CashExpert.Core;
using CashExpert.Core.Domain.Abstract;
using DevExpress.XtraEditors;
using System;
using System.Windows.Forms;

namespace CashExpert.CommonUI.Controllers
{
    //Created by Tamerlan Rustambeyli, 5/25/2018 11:53:35 AM
    public abstract class BaseController
    {
        protected IUnitOfWork DB { get { return Kernel.DB; } }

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
    }
}
