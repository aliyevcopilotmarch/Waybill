using CashExpert.Core;
using CashExpert.Core.Domain.Abstract;
using CashExpert.WindowsUI.Configuration;
using DevExpress.XtraEditors;
using System.Windows.Forms;

namespace CashExpert.WindowsUI.Controls
{
    public partial class UcBase : UserControl
    {
        public UcBase()
        {
            InitializeComponent();
        }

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

        protected Settings Settings { get { return Settings.Get(); } }
        protected IUnitOfWork DB { get { return Kernel.DB; } }
    }
}
