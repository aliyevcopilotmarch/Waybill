using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using WindowsInput;

namespace CashExpert.CommonUI.Views.Shared
{
    public partial class BaseView : XtraForm
    {
        private bool alt_f4 = false;
        IKeyboardSimulator k;

        public BaseView()
        {
            InitializeComponent();
            k = new InputSimulator().Keyboard;

            //WindowsFormsSettings.TouchScaleFactor = 1.7F;
            //WindowsFormsSettings.ScrollUIMode = ScrollUIMode.Touch;
            //WindowsFormsSettings.TouchUIMode = TouchUIMode.True;
            //WindowsFormsSettings.ShowTouchScrollBarOnMouseMove = true;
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
        protected void Shake()
        {
            int start = Left;
            var loc = new Point(Location.X, Location.Y);
            this.Location = loc;

            for (int i = 0; i < 4; i++)
            {
                Left += 6;
                Thread.Sleep(50);
                Left -= 6;
                Thread.Sleep(50);
            }
            Left = start;
        }

        protected void SimulateKeyPress(WindowsInput.Native.VirtualKeyCode key)
        {
            k.KeyPress(key);
        }
        protected void Wait() => Cursor.Current = Cursors.WaitCursor;
        protected void Default() => Cursor.Current = Cursors.Default;

        public bool CloseWithEsc { get; set; } = true;


        private void AboutClosing(object sender, FormClosingEventArgs e)
        {
            if (alt_f4)
            {
                e.Cancel = true;
                alt_f4 = false;
            }
        }
        private void KeyDowned(object sender, KeyEventArgs e)
        {
            alt_f4 = (e.KeyCode.Equals(Keys.F4) && e.Alt == true);

            if (CloseWithEsc && e.KeyCode == Keys.Escape) Close();
        }

        protected override void WndProc(ref Message m)
        {
            //Pəncərə başlığında sağ düymə ilə açılan kontekst menyunu ləğv et
            if (m.Msg == 0xa4 || m.Msg == 0x00A5)
            {
                return;
            }
            base.WndProc(ref m);
        }
    }
}
