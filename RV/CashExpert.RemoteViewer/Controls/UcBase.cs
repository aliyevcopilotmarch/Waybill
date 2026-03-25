using CashExpert.RemoteViewer.Configuration;
using DevExpress.XtraEditors;
using System.Windows.Forms;

namespace CashExpert.RemoteViewer.Controls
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

        protected void Wait() => Cursor.Current = Cursors.WaitCursor;
        protected void Default() => Cursor.Current = Cursors.Default;

        protected Settings Config { get { return Settings.Get(); } }
    }
}
