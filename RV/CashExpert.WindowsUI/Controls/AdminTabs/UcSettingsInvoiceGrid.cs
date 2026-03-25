using CashExpert.WindowsUI.Configuration;
using System;

namespace CashExpert.WindowsUI.Controls.AdminTabs
{
    public partial class UcSettingsInvoiceGrid : UcBase
    {
        InvoiceGridSettings s;
        public UcSettingsInvoiceGrid()
        {
            InitializeComponent();

            s = Settings.SettingsGrid;
        }

        private void Loaded(object sender, EventArgs e)
        {
            txtFontName.Text = s.LineFont.ToString();
            chkAllowContext.IsOn = s.AllowContextMenu;
            font.Font = s.LineFont;
        }

        private void OpenFont(object sender, EventArgs e)
        {
            font.ShowDialog();
            s.LineFont = font.Font;
            txtFontName.Text = s.LineFont.ToString();
        }

        private void Save(object sender, EventArgs e)
        {
            s.AllowContextMenu = chkAllowContext.IsOn;
            s.Save();
            Info("Yadda saxlanıldı");
        }
    }
}
