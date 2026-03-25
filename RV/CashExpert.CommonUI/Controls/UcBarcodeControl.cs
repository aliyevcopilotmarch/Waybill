using DevExpress.XtraEditors;
using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace CashExpert.CommonUI.Controls
{
    public partial class UcBarcodeControl : UserControl
    {
        public delegate void BarcodeScanHandler(string barcode, long completionMilliSeconds);
        public event BarcodeScanHandler BarcodeScanned;
        
        Stopwatch watch = new Stopwatch();
        public UcBarcodeControl()
        {
            InitializeComponent();
        }

        public SimpleButton SearchButton { get { return btnSearch; } }
        public void FocusBarcode() => txtBarcode.Focus();

        private void SearchClicked(object sender, EventArgs e)
        {
            watch.Stop();
            var duration = watch.Elapsed.TotalMilliseconds;
            watch.Reset();
            BarcodeScanned?.Invoke(txtBarcode.Text, (long)duration);
            txtBarcode.Text = null;
            txtBarcode.Focus();
        }

        private void BarcodeChanged(object sender, EventArgs e)
        {
            if (!watch.IsRunning && !txtBarcode.Text.IsEmpty())
                watch.Start();
        }

        private void FocusLeft(object sender, EventArgs e)
        {
            txtBarcode.Focus();
        }

        public bool ShowSearchButton { get { return btnSearch.Visible; } set { btnSearch.Visible = value; } }

        public void SearchBarcode()
        {
            SearchClicked(null, null);
        }
    }
}
