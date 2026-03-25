using CashExpert.Core.Business;
using System;

namespace CashExpert.Core.Domain.Entities
{
    //Created by Tamerlan Rustambeyli, 5/4/2018 5:26:37 PM
    public enum InvoiceTypes { Selling = 1, Return = 2 }


    public abstract class Invoice
    {
        private InvoiceConfiguration _config;
        private ReportConfig reportConfig;

        public Invoice()
        {
            Details = new InvoiceDetailCollection(this);
            CreationDate = DateTime.Now;
            Configuration = new InvoiceConfiguration();
        }

        public Invoice(IDiscountCalculatorAlgorithm algorithm) : base()
        {
            DiscountCalculatorAlgorithm = algorithm;
        }
        public Invoice(InvoiceConfiguration configuration, IDiscountCalculatorAlgorithm discountAlgorithm) : base()
        {
            Configuration = configuration ?? throw new ArgumentNullException("Configuration object cannot be null. Use parameterless constructor instead");
            DiscountCalculatorAlgorithm = discountAlgorithm;
        }

        public int ID { get; set; }
        public DateTime CreationDate { get; set; }
        public bool Cancelled { get; set; }
        public bool Suspended { get; set; }
        public decimal ManualDiscountPercent { get; set; }
        public decimal DiscountForAmount { get; set; }
        public decimal? PaidedAmount { get; set; }
        public decimal? CashlessPaidedAmount { get; set; }
        public bool Exported { get; set; }
        public int PrintCount { get; set; }
        public int CashMachineID { get; set; }
        public string TicketCaption { get; set; }
        public User User { get; set; }
        public Customer Customer { get; set; }
        public ReportConfig ReportConfig { get { return reportConfig ?? new ReportConfig(); } set { reportConfig = value; } }
        public InvoiceDetailCollection Details { get; set; }

        public string Barcode { get { return "CX" + CreationDate.ToString("yyyyMMddHHmmss") + CashMachineID; } }
        public abstract int BonusPrefix { get; }
        public abstract string Name { get; }
        public abstract InvoiceTypes Type { get; }

        public InvoiceConfiguration Configuration { get { return _config; } set { _config = value ?? throw new ArgumentNullException("Value cannot be null"); } }
        public IDiscountCalculatorAlgorithm DiscountCalculatorAlgorithm { get; set; }

        public decimal? CustomerBonus
        {
            get
            {
                if (Customer == null || Configuration.BonusCoefficient <= 0) return null;
                Details.ApplyDiscount();
                var totalBonusAmount = Details.GetTotalBonusAmount();
                if (Customer.MinAmountForBonus > totalBonusAmount) return null;

                return BonusPrefix * (totalBonusAmount / Configuration.BonusCoefficient);
            }
        }
        public InvoiceResult Result { get { Details.ApplyDiscount(); return new InvoiceResult(this); } }

        public bool ShouldSerializeDiscountCalculatorAlgorithm() => false;
    }

    public struct InvoiceResult
    {
        public InvoiceResult(Invoice inv)
        {
            AmountWithoutDiscount = inv.Details.GetAmountWithoutDiscount();
            FinalAmount = inv.Details.GetFinalAmount();
            TotalDiscountAmount = AmountWithoutDiscount - FinalAmount;
            TotalDiscountPercent = AmountWithoutDiscount <= 0 ? 0 : (TotalDiscountAmount * 100 / AmountWithoutDiscount);
        }

        public decimal AmountWithoutDiscount { get; private set; }
        public decimal FinalAmount { get; private set; }
        public decimal TotalDiscountPercent { get; private set; }
        public decimal TotalDiscountAmount { get; private set; }
    }
}
