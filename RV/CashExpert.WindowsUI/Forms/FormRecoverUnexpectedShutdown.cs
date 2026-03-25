using CashExpert.CommonUI.Forms;
using CashExpert.Core.Domain.Entities;
using System;

namespace CashExpert.WindowsUI.Forms
{
    public partial class FormRecoverUnexpectedShutdown : FormTool
    {
        public FormRecoverUnexpectedShutdown(Invoice inv)
        {
            InitializeComponent();

            lblInvName.Text = inv.Name;
            //lblDate.Text = inv.CreationDate.ToString("D") + ", saat " + inv.CreationDate.ToString("HH:mm");
            lblDate.Text = inv.CreationDate.ToString("dd.MM.yyyy HH:mm");
            lblAmount.Text = inv.Result.FinalAmount.ToDecimalString();
        }

        private void btnCont_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            pictureBox1.Visible = !pictureBox1.Visible;
        }
    }
}
