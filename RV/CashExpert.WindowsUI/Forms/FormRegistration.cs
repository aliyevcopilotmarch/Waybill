using CashExpert.CommonUI.Forms;
using TxLicenseManager;

namespace CashExpert.WindowsUI.Forms
{
    public partial class FormRegistration : FormTool
    {
        LicenseManager mgr;
        public FormRegistration()
        {
            InitializeComponent();

            mgr = new LicenseManager(Program.InternalSoftwareName);
            txtHardwareId.Text = mgr.GetHardwareId();
        }

        private void RegisterSoftware(object sender, System.EventArgs e)
        {
            try
            {
                mgr.RegisterSoftware(mgr.GetHardwareId(), txtActivationCode.Text);
                Info("Proqram müvəffəqiyyətlə aktivləşdirildi!");
                Close();
            }
            catch
            {
                Warning("Aktivasiya kodu düzgün deyil!");
            }
        }
    }
}
