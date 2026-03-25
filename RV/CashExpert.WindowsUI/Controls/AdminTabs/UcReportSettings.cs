using CashExpert.WindowsUI.Configuration;
using System;

namespace CashExpert.WindowsUI.Controls.AdminTabs
{
    public partial class UcReportSettings : UcBase
    {
        ReportSettings s;
        public UcReportSettings()
        {
            InitializeComponent();

            s = ReportSettings.Get();

            txtReportCaption.Text = s.ReportCaption;
            txtReportBottom.Text = s.ReportBottom;
            txtLeftPadding.Text = s.LeftPadding.ToString();
            chkPrintDirectly.IsOn = s.PrintDirectly;
            chkPrintBarcode.IsOn = s.PrintBarcode;
        }

        private void Save(object sender, EventArgs e)
        {
            s.ReportCaption = txtReportCaption.Text;
            s.ReportBottom = txtReportBottom.Text;
            s.LeftPadding = Convert.ToInt32(txtLeftPadding.Text);
            s.PrintBarcode = chkPrintBarcode.IsOn;
            s.PrintDirectly = chkPrintDirectly.IsOn;
            s.Save();
            Info("Yadda saxlanıldı");
        }

        private void txtReportBottom_EditValueChanged(object sender, EventArgs e)
        {

        }
    }
}
