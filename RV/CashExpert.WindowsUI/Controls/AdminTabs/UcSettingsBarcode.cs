using CashExpert.WindowsUI.Configuration;
using System;

namespace CashExpert.WindowsUI.Controls.AdminTabs
{
    public partial class UcSettingsBarcode : UcBase
    {
        BarcodeSettings s;
        public UcSettingsBarcode()
        {
            InitializeComponent();

            s = Settings.SettingsBarcode;
        }

        private void Loaded(object sender, EventArgs e)
        {
            txtBarcodeStartIndex.Text = s.BarcodeStartIndex.ToString();
            txtBarcodeLength.Text = s.BarcodeLength.ToString();
            txtQuantityStartIndex.Text = s.QuantityStartIndex.ToString();
            txtQuantityLength.Text = s.QuantityLength.ToString();
            txtCompleteTimeout.Text = s.BarcodeCompletionTimeout.ToString();
        }

        private void Save(object sender, EventArgs e)
        {
            s.BarcodeStartIndex = Convert.ToInt32(txtBarcodeStartIndex.Text);
            s.BarcodeLength = Convert.ToInt32(txtBarcodeLength.Text);
            s.QuantityStartIndex = Convert.ToInt32(txtQuantityStartIndex.Text);
            s.QuantityLength = Convert.ToInt32(txtQuantityLength.Text);
            s.BarcodeCompletionTimeout = Convert.ToInt32(txtCompleteTimeout.Text);
            s.Save();
            Info("Yadda saxlanıldı");
        }


    }
}
