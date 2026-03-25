using CashExpert.Core.Domain.Entities;
using System.Windows.Forms;

namespace CashExpert.WindowsUI.Controls
{
    public partial class UcBonusInfo : UserControl
    {
        public UcBonusInfo()
        {
            InitializeComponent();
        }
        public void SetInvoice(Invoice inv)
        {
            var cust = inv.Customer;
            var custBonus = inv.CustomerBonus ?? 0;
            txtCustomerName.Text = cust.FullName;
            txtCustomerCardNumber.Text = cust.BonusCardNumber;
            txtCustomerDiscountPercent.Text = cust.DiscountPercent + "%";

            var initial = inv.Configuration.IntegralBonus ? (int)cust.InitialBonusScore : cust.InitialBonusScore;
            var calculated = inv.Configuration.IntegralBonus ? (int)custBonus : custBonus;
            var total = inv.Configuration.IntegralBonus ? (int)(inv.Customer.InitialBonusScore + custBonus) : (inv.Customer.InitialBonusScore + custBonus);

            txtInitialBonus.Text = initial.ToString();
            txtInvoiceBonus.Text = calculated.ToString();
            txtCustomerFinalBonus.Text = total.ToString();
        }


    }
}
