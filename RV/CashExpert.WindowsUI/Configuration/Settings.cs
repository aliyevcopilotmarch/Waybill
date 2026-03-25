using System.Configuration;

namespace CashExpert.WindowsUI.Configuration
{
    //Created by Tamerlan Rustambeyli, 5/9/2018 9:52:43 AM
    public class Settings : ApplicationSettingsBase
    {
        private static Settings x;
        private Settings()
        {
            SettingsGeneral = GeneralSettings.Get();
            SettingsBarcode = BarcodeSettings.Get();
            SettingsReport = ReportSettings.Get();
            SettingsUI = UISettings.Get();
            SettingsGrid = InvoiceGridSettings.Get();
        }
         
        public static Settings Get()
        {
            if (x == null)
            {
                x = new Settings();
                x.Upgrade();
            }
            return x;
        }

        public GeneralSettings SettingsGeneral { get; private set; }
        public BarcodeSettings SettingsBarcode { get; private set; }
        public ReportSettings SettingsReport { get; private set; }
        public UISettings SettingsUI { get; private set; }
        public InvoiceGridSettings SettingsGrid { get; private set; }

        public override void Save()
        {
            base.Save();
            SettingsGeneral.Save();
            SettingsBarcode.Save();
            SettingsReport.Save();
            SettingsGrid.Save();
        }
    }
}
