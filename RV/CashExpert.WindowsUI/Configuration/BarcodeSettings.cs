using System.Configuration;
using System.Data.SqlClient;

namespace CashExpert.WindowsUI.Configuration
{
    //Created by Tamerlan Rustambeyli, 5/9/2018 10:54:09 AM
    public class BarcodeSettings : ApplicationSettingsBase
    {
        private static BarcodeSettings x;
        private BarcodeSettings()
        {

        }
        public static BarcodeSettings Get()
        {
            if(x == null)
            {
                x = new BarcodeSettings();
                x.Upgrade();
            }
            return x;
        }

        [UserScopedSetting]
        [DefaultSettingValue("0")]
        public int BarcodeStartIndex
        {
            set { this["BarcodeStartIndex"] = value; }
            get { return (int)this["BarcodeStartIndex"]; }
        }

        [UserScopedSetting]
        [DefaultSettingValue("7")]
        public int BarcodeLength
        {
            set { this["BarcodeLength"] = value; }
            get { return (int)this["BarcodeLength"]; }
        }

        [UserScopedSetting]
        [DefaultSettingValue("7")]
        public int QuantityStartIndex
        {
            set { this["QuantityStartIndex"] = value; }
            get { return (int)this["QuantityStartIndex"]; }
        }

        [UserScopedSetting]
        [DefaultSettingValue("5")]
        public int QuantityLength
        {
            set { this["QuantityLength"] = value; }
            get { return (int)this["QuantityLength"]; }
        }

        [UserScopedSetting]
        [DefaultSettingValue("500")]
        public int BarcodeCompletionTimeout
        {
            set { this["BarcodeCompletionTimeout"] = value; }
            get { return (int)this["BarcodeCompletionTimeout"]; }
        }

    }
}
