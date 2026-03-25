using System.Configuration;
using System.Drawing;

namespace CashExpert.WindowsUI.Configuration
{
    //Created by Tamerlan Rustambeyli, 5/16/2018 4:45:46 PM
    public class InvoiceGridSettings : ApplicationSettingsBase
    {
        private static InvoiceGridSettings x;
        private InvoiceGridSettings()
        {

        }

        public static InvoiceGridSettings Get()
        {
            if (x == null)
            {
                x = new InvoiceGridSettings();
                x.Upgrade();
            }
            return x;
        }

        [UserScopedSetting]
        [DefaultSettingValue("False")]
        public bool AllowContextMenu { get { return (bool)this["AllowContextMenu"]; } set { this["AllowContextMenu"] = value; } }

        [UserScopedSetting]
        public Font LineFont
        {
            get
            {
                var f = (Font)this["LineFont"];
                return f ?? new Font("Tahoma", 8, FontStyle.Regular);
            }
            set { this["LineFont"] = value; }
        }
    }
}
