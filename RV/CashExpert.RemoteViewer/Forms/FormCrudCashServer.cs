using CashExpert.CommonUI.Forms;
using CashExpert.RemoteViewer.Configuration;
using CashExpert.RemoteViewer.Models;
using System;
using System.Data.SqlClient;

namespace CashExpert.RemoteViewer.Forms
{
    public partial class FormCrudCashServer : FormTool
    {
        CashServer s;
        bool isNew = false;
        public FormCrudCashServer(CashServer s)
        {
            InitializeComponent();

            this.s = s;
            if(s != null)
            {
                txtMachineName.Text = s.MachineName;
                txtServerAddress.Text = s.ServerAddress;
                txtUsername.Text = s.Username;
                txtPassword.Text = s.Password;
            }
            if (this.s == null)
            {
                this.s = new CashServer();
                isNew = true;
            }
        }

        private void Save(object sender, EventArgs e)
        {
            if (txtMachineName.Text.IsEmpty()) { txtMachineName.ErrorText = "Boş ola bilməz"; return; }
            if (txtServerAddress.Text.IsEmpty()) { txtServerAddress.ErrorText = "Boş ola bilməz"; return; }
            if (txtUsername.Text.IsEmpty()) { txtUsername.ErrorText = "Boş ola bilməz"; return; }
            if (txtPassword.Text.IsEmpty()) { txtPassword.ErrorText = "Boş ola bilməz"; return; }

            s.MachineName = txtMachineName.Text;
            s.ServerAddress = txtServerAddress.Text;
            s.Username = txtUsername.Text;
            s.Password = txtPassword.Text;

            if(isNew)
            {
                Settings.Get().Servers.Add(s);
            }
            Settings.Get().Save();
            Close();
        }

        private void CheckConnection(object sender, EventArgs e)
        {
            try
            {
                Wait();
                SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder();
                builder.DataSource =  txtServerAddress.Text;
                builder.UserID = txtUsername.Text;
                builder.Password = txtPassword.Text;
                builder.InitialCatalog = "CashExpert";
                builder.ConnectTimeout = 7;

                using (SqlConnection conn = new SqlConnection(builder.ToString()))
                {
                    conn.Open();
                    conn.Close();
                    Info("Müvəffəqiyyət");
                }
                Default();
            }
            catch (Exception ex)
            {
                Warning(ex.Message, "Qoşulma uğursuzdur");
            }
            Default();
        }
    }
}
