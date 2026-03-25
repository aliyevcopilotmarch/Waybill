using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace CashExpert.CommonUI.Controls
{
    public partial class UcSimpleBarcodeControl : UserControl
    {
        Stopwatch watch;
        public UcSimpleBarcodeControl()
        {
            InitializeComponent();

            watch = new Stopwatch();
        }

        public bool UseSystemPasswordChar { get { return txtBarcode.Properties.UseSystemPasswordChar; } set { txtBarcode.Properties.UseSystemPasswordChar = true; } }
        public long ElapsedTime { set; get; }
        public override string Text { get => txtBarcode.Text; set => txtBarcode.Text = value; }

        private void BarcodeChanged(object sender, EventArgs e)
        {
            //if (txtBarcode.Text.Length > 1) return;
            if (!watch.IsRunning)
            {
                watch.Reset();
                watch.Start();
            }

        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter)
            {
                watch.Stop();
                ElapsedTime = watch.ElapsedMilliseconds;
                watch.Reset();
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        public new void Select()
        {
            txtBarcode.Select();
            txtBarcode.Focus();
        }
    }
}
