using System;

namespace CashExpert.Core.Domain.Entities
{
    //Created by Tamerlan Rustambeyli, 5/4/2018 5:26:27 PM
    public class InvoiceDetail
    {
        public InvoiceDetail(Invoice invoice, Product product)
        {
            Invoice = invoice;
            Product = product;
        }

        public int ID { get; set; }
        public decimal Quantity { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsGift { get; set; }
        public DateTime ScanDate { get; set; }
        public Invoice Invoice { get; private set; }
        public Product Product { get; private set; }

        //Business
        //public decimal TotalDiscountPercent { get { return Invoice.DiscountCalculatorAlgorithm.GetTotalDiscountPercentForRow(this); } }
        public decimal TotalDiscountPercent { get; set; }
        public decimal SoldPrice { get { return Product.Price - (Product.Price * TotalDiscountPercent / 100); } }
        public decimal Amount { get { return (IsDeleted || IsGift) ? 0 : Quantity * SoldPrice; } }
        public decimal OriginalAmount { get { return IsDeleted || IsGift ? 0 : Product.Price * Quantity; } }
        public decimal TotalDiscountAmount { get { return OriginalAmount - Amount; } }
        public decimal CalculatedBonus { get; private set; }

        public static InvoiceDetail Create(Invoice inv, Product pr)
        {
            return new InvoiceDetail(inv, pr)
            {
                IsDeleted = false,
                IsGift = false,
                ScanDate = DateTime.Now
            };
        }
        public void ApplyDiscount()
        {
            if (!Product.AllowDiscount) TotalDiscountPercent = 0;
            else TotalDiscountPercent = Invoice.DiscountCalculatorAlgorithm.GetTotalDiscountPercentForRow(this);
        }
    }
}
