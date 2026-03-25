using CashExpert.CommonUI.Reporting;
using CashExpert.Core.Domain.Entities;
using System.Configuration;

namespace CashExpert.WindowsUI.Configuration
{
    //Created by Tamerlan Rustambeyli, 5/9/2018 10:12:50 AM
    public class ReportSettings : ApplicationSettingsBase
    {
        private static ReportSettings x;
        private ReportSettings()
        {

        }
        public static ReportSettings Get()
        {
            if(x == null)
            {
                x = new ReportSettings();
                x.Upgrade();
            }
            return x;
        }


        public enum ReportTypes { StandartReport80mm = 1 }

        [UserScopedSetting]
        public string ReportCaption { get { return (string)this["ReportCaption"]; } set { this["ReportCaption"] = value; } }

        [UserScopedSetting]
        public string ReportBottom { get { return (string)this["ReportBottom"]; } set { this["ReportBottom"] = value; } }

        [UserScopedSetting]
        [DefaultSettingValue("True")]
        public bool PrintDirectly { get { return (bool)this["PrintDirectly"]; } set { this["PrintDirectly"] = value; } }

        [UserScopedSetting]
        [DefaultSettingValue("TypeName")]
        public ReportTypes ReportType { get { return (ReportTypes)this["ReportTypes"]; } set { this["ReportTypes"] = value; } }

        [UserScopedSetting]
        [DefaultSettingValue("5")]
        public int LeftPadding { get { return (int)this["LeftPadding"]; } set { this["LeftPadding"] = value; } }

        [UserScopedSetting]
        [DefaultSettingValue("True")]
        public bool PrintBarcode { get { return (bool)this["PrintBarcode"]; } set { this["PrintBarcode"] = value; } }

        public ReportConfig ToPrintConfig()
        {
            return new ReportConfig
            {
                LeftPadding = this.LeftPadding,
                PrintBarcode = this.PrintBarcode,
                PrintDirectly = this.PrintDirectly,
                ReportBottom = this.ReportBottom,
                ReportCaption = this.ReportCaption
            };
        }
    }
}

