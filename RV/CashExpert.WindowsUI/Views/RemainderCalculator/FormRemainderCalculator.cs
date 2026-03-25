using CashExpert.CommonUI.Views.Abstract;
using CashExpert.CommonUI.Views.Shared;
using CashExpert.WindowsUI.Models;
using CashExpert.WindowsUI.Views.Abstract;
using System;
using System.Drawing;

namespace CashExpert.WindowsUI.Views
{
    public partial class FormRemainderCalculator : ToolView, IRemainderCalculatorView
    {
        decimal? _payment;
        decimal cardPayment;
        decimal amount;

        public event ViewClosedEventHandler ViewClosed;

        public FormRemainderCalculator()
        {
            InitializeComponent();
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            try
            {
                _payment = Convert.ToDecimal(txtPayment.Text);
                cardPayment = Convert.ToDecimal(txtCardPayment.Text);

                if (_payment <= 0)
                {
                    Shake();
                    _payment = null;
                    return;
                }

                if(cardPayment <= 0)
                {
                    Shake();
                    cardPayment = 0;
                    return;
                }

                var remainder = _payment + cardPayment - amount;
                if (remainder < 0 || _payment < remainder)
                {
                    Shake();
                    return;
                }
            }
            catch { }
            Close();
        }

        public Payment ShowView(decimal amount)
        {
            this.amount = amount;
            txtAmount.Text = amount.ToDecimalString();

            ShowDialog();
            return new Payment() { CashPayment = _payment, CashlessPayment = cardPayment };
        }

        private void PaymentChanged(object sender, EventArgs e)
        {
            try
            {
                decimal demoCardPayment = Convert.ToDecimal(txtCardPayment.Text);
                if (demoCardPayment <= 0) demoCardPayment = 0;
                var x = Convert.ToDecimal(txtPayment.Text);
                txtRemainder.Text = (x - amount + demoCardPayment).ToDecimalString();

            }
            catch { }
        }

        private void Loaded(object sender, EventArgs e)
        {
            
            txtPayment.Select();
            txtPayment.Focus();
        }

        public void CloseView()
        {
            Close();
        }

        private void labelControl3_Click(object sender, EventArgs e)
        {

        }
    }
}
