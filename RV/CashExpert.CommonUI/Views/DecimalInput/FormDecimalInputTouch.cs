using CashExpert.CommonUI.Views.Abstract;
using CashExpert.CommonUI.Views.Shared;
using DevExpress.XtraEditors;
using System;

namespace CashExpert.CommonUI.Views
{
    public partial class FormDecimalInputTouch : ToolView, IDecimalInputView
    {
        decimal? dc = null;
        private decimal min;
        private decimal max;

        public FormDecimalInputTouch()
        {
            InitializeComponent();
        }

        public event ViewClosedEventHandler ViewClosed;

        public void CloseView()
        {
            throw new NotImplementedException();
        }


        public decimal? ShowView(int decimalPlaces, decimal currentValue, string caption, decimal min = 0.1M, decimal max = 9999999)
        {
            dc = null;
            this.min = min;
            this.max = max;
            this.Text = caption;
            txtValue.Properties.Mask.EditMask = decimalPlaces == 0 ? "d" : "n" + decimalPlaces;
            txtValue.Text = currentValue.ToString();
            ShowDialog();
            return dc;
        }

        private void ButtonsClick(object sender, EventArgs e)
        {
            SimpleButton btn = sender as SimpleButton;
            if (btn == btnDopdop)
            {
                dc = Convert.ToDecimal(txtValue.Text);
                if (dc == null || dc < min || dc > max) 
                {
                    dc = null;
                    Shake(); return;
                }
            }
            Close();
        }

        private void Spining(object sender, DevExpress.XtraEditors.Controls.SpinEventArgs e)
        {
            try
            {
                if (e.IsSpinUp) return;
                decimal x = Convert.ToDecimal(txtValue.Text);
                if (x - 1 <= min) e.Handled = true;
            }
            catch { }
        }
    }
}
