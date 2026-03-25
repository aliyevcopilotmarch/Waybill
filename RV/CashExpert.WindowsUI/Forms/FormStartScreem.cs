using CashExpert.CommonUI.Forms;
using CashExpert.Core.Factory;
using CashExpert.WindowsUI.Configuration;
using System;
using System.Drawing;
using System.Reflection;
using System.Threading.Tasks;

namespace CashExpert.WindowsUI.Forms
{
    public partial class FormStartScreem : FormMovable
    {
        public FormStartScreem()
        {
            InitializeComponent();

            labelControl2.Font = new Font(Program.AppFont, 25, FontStyle.Regular);
            lblVersion.Text = "Version " + Assembly.GetExecutingAssembly().GetName().Version.ToString();
        }

        private async void Loaded(object sender, EventArgs e)
        {
            await Init();
        }

        private async Task Init()
        {
            try
            {
                marqueeProgressBarControl1.Visible = true;
                linkSettings.Visible = false;
                lblProgress.ForeColor = Color.FromArgb(240, 240, 240);

                //lblProgress.Text = "Məlumat bazası konfiqurasiya olunur...";
                lblProgress.Text = "მონაცემების ბაზა კონფიგურირდება...";

                var ss = DbSettings.Get().GetConnectionString();
                Core.Kernel.DB = await DatabaseContextFactory.CreateSqlDatabaseAsync(ss);
                await Task.Delay(2500);
                DialogResult = System.Windows.Forms.DialogResult.OK ;
                Close();
            }
            catch(Exception ex)
            {
                lblProgress.ForeColor = Color.OrangeRed;
                marqueeProgressBarControl1.Visible = false;
                lblProgress.Text = "XƏTA: Serverin konfiqurasiyası uğursuzdur!";
                linkSettings.Visible = true;
            }
        }

        private async void OpenSettings(object sender, EventArgs e)
        {
            using (FormDbSettings frm = new FormDbSettings())
            {
                frm.ShowDialog();
                await Init();
            }
        }

        private void CloseApp(object sender, EventArgs e)
        {
            Close();
        }
    }
}
