using CashExpert.CommonUI.Forms;
namespace CashExpert.WindowsUI.Forms
{
    public partial class FormSettings : FormBase
    {
        public FormSettings()
        {
            InitializeComponent();
        }

        private void FormSettings_Load(object sender, System.EventArgs e)
        {
            backstageViewControl1.SelectedTab = tabGeneral;
        }

        private void tabGeneral_SelectedChanged(object sender, DevExpress.XtraBars.Ribbon.BackstageViewItemEventArgs e)
        {

        }
    }
}
