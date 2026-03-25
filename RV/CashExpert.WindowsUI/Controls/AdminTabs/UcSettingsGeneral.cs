using CashExpert.Core.Domain.Entities;
using CashExpert.WindowsUI.Configuration;
using System;

namespace CashExpert.WindowsUI.Controls.AdminTabs
{
    public partial class UcSettingsGeneral : UcBase
    {
        GeneralSettings s;
        public UcSettingsGeneral()
        {
            InitializeComponent();
        }

        private void Save(object sender, EventArgs e)
        {
            if(cmbCashMachineNumber.SelectedItem==null)
            {
                Warning("Kassa aparatının nömrəsini seçin");
                return;
            }

            s.AuthenticationMode = (AuthenticationModes)rdAuthenticationType.EditValue;
            s.BarcodeNotFoundSound = txtGoodNotFound.Text;
            s.CashMachineID = Convert.ToInt32(cmbCashMachineNumber.SelectedItem);
            s.AskQuantityOnFastSelection = chkAskQuantityFastSelection.IsOn;
            s.AdminPassword = txtAdminPassword.Text;
            s.ServerAddress = txtServerAddress.Text;
            s.DProgLocation = txtAdminPassword.Text;
            s.OperatorNumber = Convert.ToInt32(txtOperationNumber.Text);
            s.OperatorPassword = txtOperationPassword.Text;
            s.AskOnlyFiscal = askOnlyFiscal.IsOn;
            s.DP25Port = comboDp25Port.SelectedItem.ToString();
            s.TaxType = cboTaxType.SelectedItem.ToString();
            s.Save();
            Info("Yadda saxlanıldı");
        }

        private void OpenFile(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            txtGoodNotFound.Text = openFileDialog1.FileName;
        }

        private void OpenDirectory(object sender, EventArgs e)
        {
            openFolderBrowserDialog.ShowDialog();
            txtAdminPassword.Text = openFolderBrowserDialog.SelectedPath;
        }

        private void Loaded(object sender, EventArgs e)
        {
            s = GeneralSettings.Get();

            rdAuthenticationType.EditValue = (int)s.AuthenticationMode;
            txtGoodNotFound.Text = s.BarcodeNotFoundSound;
            cmbCashMachineNumber.SelectedItem = s.CashMachineID.ToString();
            chkAskQuantityFastSelection.IsOn = s.AskQuantityOnFastSelection;
            txtAdminPassword.Text = s.AdminPassword;
            txtAdminPassword.Text = s.DProgLocation;
            txtServerAddress.Text = s.ServerAddress;
            txtOperationNumber.Text = s.OperatorNumber.ToString();
            txtOperationPassword.Text = s.OperatorPassword;
            askOnlyFiscal.IsOn = s.AskOnlyFiscal;
            comboDp25Port.SelectedItem = s.DP25Port.ToString();
            cboTaxType.SelectedItem = s.TaxType.ToString();
        }

        private void txtDprogLocation_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void labelControl7_Click(object sender, EventArgs e)
        {

        }

        private void labelControl4_Click(object sender, EventArgs e)
        {

        }
    }
}
