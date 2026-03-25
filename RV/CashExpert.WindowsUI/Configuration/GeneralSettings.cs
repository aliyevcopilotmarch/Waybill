using CashExpert.Core.Domain.Entities;
using System.Configuration;

namespace CashExpert.WindowsUI.Configuration
{
    //Created by Tamerlan Rustambeyli, 5/16/2018 4:33:45 PM
    public class GeneralSettings : ApplicationSettingsBase
    {
        static GeneralSettings _x;
        private GeneralSettings()
        {

        }

        public static GeneralSettings Get()
        {
            if (_x == null)
            {
                _x = new GeneralSettings();
                _x.Upgrade();
            }
            return _x;
        }

        [UserScopedSetting]
        public string AdminPassword { get { return (string)this["AdminPassword"]; } set { this["AdminPassword"] = value; } }


        [UserScopedSetting]
        [DefaultSettingValue("1")]
        public AuthenticationModes AuthenticationMode { get { return (AuthenticationModes)this["AuthenticationMode"]; } set { this["AuthenticationMode"] = value; } }

        [UserScopedSetting]
        public string LastLoggedUsername { get { return (string)this["LastLoggedUsername"]; } set { this["LastLoggedUsername"] = value; } }

        [UserScopedSetting]
        public string BarcodeNotFoundSound { get { return (string)this["BarcodeNotFoundSound"]; } set { this["BarcodeNotFoundSound"] = value; } }

        [UserScopedSetting]
        public string DProgLocation { get { return (string)this["DProgLocation"]; } set { this["DProgLocation"] = value; } }

        [UserScopedSetting]
        [DefaultSettingValue("-1")]
        public int CashMachineID { get { return (int)this["CashMachineID"]; } set { this["CashMachineID"] = value; } }

        [UserScopedSetting]
        [DefaultSettingValue("False")]
        public bool AskQuantityOnFastSelection { get { return (bool)this["AskQuantityOnFastSelection"]; } set { this["AskQuantityOnFastSelection"] = value; } }

        [UserScopedSetting]
        [DefaultSettingValue("False")]
        public bool AskOnlyFiscal { get { return (bool)this["AskOnlyFiscal"]; } set { this["AskOnlyFiscal"] = value; } }

        [UserScopedSetting]
        [DefaultSettingValue("None")]
        public string TaxType { get { return (string)this["TaxType"]; } set { this["TaxType"] = value; } }

        [UserScopedSetting]
        [DefaultSettingValue("http://LocalHost:4444/")]
        public string ServerAddress { get { return (string)this["ServerAddress"]; } set { this["ServerAddress"] = value; } }

        [UserScopedSetting]
        [DefaultSettingValue("COM4")]
        public string DP25Port { get { return (string)this[nameof(DP25Port)]; } set { this[nameof(DP25Port)] = value; } }

        [UserScopedSetting]
        [DefaultSettingValue("0")]
        public int OperatorNumber { get { return (int)this["OperatorNumber"]; } set { this["OperatorNumber"] = value; } }

        [UserScopedSetting]
        public string OperatorPassword { get { return (string)this["OperatorPassword"]; } set { this["OperatorPassword"] = value; } }

    }
}
