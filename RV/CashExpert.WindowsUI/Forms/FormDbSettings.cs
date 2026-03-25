using CashExpert.CommonUI.Forms;
using CashExpert.WindowsUI.Configuration;
using System;
using System.Data.SqlClient;

namespace CashExpert.WindowsUI.Forms
{
    public partial class FormDbSettings : FormTool
    {
        DbSettings s;
        public FormDbSettings()
        {
            InitializeComponent();

            try
            {
                s = DbSettings.Get();

                txtServer.Text = s.ServerName;
                txtUsername.Text = s.UserName;
                txtPassword.Text = s.Password;
            }
            catch { }
        }

        private void CheckConnection(object sender, EventArgs e)
        {
            try
            {
                Wait();
                SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder();
                builder.DataSource = txtServer.Text;
                builder.UserID = txtUsername.Text;
                builder.Password = txtPassword.Text;
                builder.InitialCatalog = "master";
                builder.ConnectTimeout = 7;

                using (SqlConnection conn = new SqlConnection(builder.ToString()))
                {
                    conn.Open();
                    conn.Close();
                    Info("Müvəffəqiyyət");
                }
                Default();
            }
            catch(Exception ex)
            {
                Warning(ex.Message, "Qoşulma uğursuzdur");
            }
            Default();
        }

        private void Save(object sender, EventArgs e)
        {
            s.ServerName = txtServer.Text;
            s.UserName = txtUsername.Text;
            s.Password = txtPassword.Text;

            s.Save();
            Close();
        }
    }
}
