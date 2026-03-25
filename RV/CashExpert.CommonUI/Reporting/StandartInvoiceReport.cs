using CashExpert.Core.Domain.Entities;
using DevExpress.XtraReports.UI;
using System;

namespace CashExpert.CommonUI.Reporting
{
    public partial class StandartInvoiceReport : XtraReport, IReport
    {
        public StandartInvoiceReport(Invoice inv)
        {
            InitializeComponent();

            ShowPrintMarginsWarning = false;
            ShowPreviewMarginLines = false;
            ShowPrintStatusDialog = false;

            var rs = inv.Result;

            lblCaption.Text = inv.ReportConfig.ReportCaption;
            bcBarcode.Text = inv.ReportConfig.PrintBarcode ? inv.Barcode.Trim() : null;
           
            lblInvoiceName.Text = inv.Name.ToUpper();

            //lbldate.Text = inv.CreationDate.ToString("D") + ", saat " + inv.CreationDate.ToString("HH:mm");
            lbldate.Text = inv.CreationDate.ToString("dd/MM/yyyy HH:mm");
            lblUsername.Text = inv.User.Fullname;
            lblCashMachineNumber.Text = inv.CashMachineID.ToString();

            DataSource = inv.Details;
            lblProductName.DataBindings.Add("Text", inv.Details, "Product.Name");
            lblBarcode.DataBindings.Add("Text", inv.Details, "Product.Barcode");
            lblPrice.DataBindings.Add("Text", inv.Details, "SoldPrice", "{0:N2}");
            lblQuantity.DataBindings.Add("Text", inv.Details, "Quantity", "{0:N3}");
            lblAmount.DataBindings.Add("Text", inv.Details, "Amount", "{0:N2}");

            if (rs.TotalDiscountPercent > 0)
            {
                lblTotalOriginal.Text = rs.AmountWithoutDiscount.ToDecimalString();
                lblDiscount.Text = string.Format("{0:N2}, {1:N2}%", rs.TotalDiscountAmount, Math.Round(rs.TotalDiscountPercent));
            }
            else
            {
                lblTotalOriginal.Text = lblDiscount.Text = null;
                lblTotalOriginalText.Visible = lblDiscountText.Visible = false;
            }

            var payment = inv.PaidedAmount == null  ? rs.FinalAmount : inv.PaidedAmount.Value;
            inv.PaidedAmount = payment;
            lblFinal.Text = rs.FinalAmount.ToDecimalString();
            lblPayment.Text = payment.ToDecimalString();
            decimal cashlessPayment = 0;
            if (inv.CashlessPaidedAmount != null)
                cashlessPayment = (decimal)inv.CashlessPaidedAmount;
            lblCashlessPayment.Text = cashlessPayment.ToDecimalString();
            lblPaymentRemainder.Text = (payment + cashlessPayment - rs.FinalAmount).ToDecimalString();


            if (inv.Customer != null)
            {
                lblCustomerName.Text = inv.Customer.FullName.ToUpper();
                var custBonus = inv.CustomerBonus ?? 0;
                var initial = inv.Configuration.IntegralBonus ? (int)inv.Customer.InitialBonusScore : inv.Customer.InitialBonusScore;
                var calculated = inv.Configuration.IntegralBonus ? (int)custBonus : custBonus;
                var total = inv.Configuration.IntegralBonus ? (int)(inv.Customer.InitialBonusScore + custBonus) : (inv.Customer.InitialBonusScore + custBonus);

                lblInitialBonus.Text = initial.ToDecimalString();
                lblInvoiceBonus.Text = calculated.ToDecimalString();
                lblLastBonus.Text = total.ToDecimalString();
            }
            else
            {
                lblCustomerName.Text = lblInitialBonus.Text = lblInvoiceBonus.Text = lblLastBonus.Text = null;
                lblCustomerNameText.Visible = lblInitialBonusText.Visible = lblInvoiceBonusText.Visible = lblFinalBonusText.Visible = false;
            }

            lblBottom.Text = inv.ReportConfig.ReportBottom;
        }

        public void PrintDirectly()
        {
            this.Print();
        }
        public void ShowPreview()
        {
            this.ShowPreviewDialog();
        }
    }
}
