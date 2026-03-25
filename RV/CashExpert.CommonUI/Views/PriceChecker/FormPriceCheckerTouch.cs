using CashExpert.CommonUI.Views.Abstract;
using CashExpert.CommonUI.Views.Shared;
using CashExpert.Core.Domain.Entities;
using System;
using System.Windows.Forms;

namespace CashExpert.CommonUI.Views
{
    public partial class FormPriceCheckerTouch : ToolView, IPriceCheckerView
    {
        public FormPriceCheckerTouch()
        {
            InitializeComponent();
        }

        public event StringSelectionEventHandler ObjectScanned;
        public event ViewClosedEventHandler ViewClosed;

        private void Search(object sender, EventArgs e)
        {
            if (txtBarcode.Text.IsEmpty())
            {
                Shake();
                return;
            }
            ObjectScanned?.Invoke(txtBarcode.Text);
            
        }

        private void Loaded(object sender, EventArgs e)
        {
            txtBarcode.Select();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Delete) txtBarcode.Text = null;
            return base.ProcessCmdKey(ref msg, keyData);
        }

        public void ShowView()
        {
            ShowDialog();
        }

        public void SetProduct(Product pr)
        {
            if (pr == null)
            {
                //lblProductName.Text = "Məhsul tapılmadı!";
                lblProductName.Text = "პროდუქცია არ მოიძებნება";

                return;
            }
            txtBarcode.Text = null;
            lblProductName.Text = pr.Name;
            //lblPrice.Text = pr.Price.ToDecimalString() + " AZN";

            lblPrice.Text = pr.Price.ToDecimalString() + " ლარი";
        }

        public void CloseView()
        {
            throw new NotImplementedException();
        }
    }
}
