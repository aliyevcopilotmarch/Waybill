using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace CashExpert.Core.Domain.Entities
{
    //Created by Tamerlan Rustambeyli, 5/4/2018 5:35:27 PM
    public class InvoiceDetailCollection : Collection<InvoiceDetail>
    {
        public delegate void DetailChangedEventHandler(int rowIndex);
        public event DetailChangedEventHandler DetailChanged;

        public InvoiceDetailCollection(Invoice inv)
        {
            Invoice = inv;
        }

        public Invoice Invoice { get; set; }

        public decimal GetAmountWithoutTax()
        {
            return this.Where(x=>x.Product.Barcode.StartsWith("11")).Sum(x => Math.Round(x.Amount, 2));
        }
        public decimal GetAmountWithoutDiscount()
        {
            return this.Sum(x => Math.Round(x.OriginalAmount, 2));
        }
        public decimal GetFinalAmount()
        {
            return this.Sum(x => Math.Round(x.Amount, 2));
        }
        public void ApplyDiscount()
        {
            if (Invoice.DiscountCalculatorAlgorithm == null) return;
            foreach (var item in this)
            {
                item.ApplyDiscount();
            }
        }
        public decimal GetTotalBonusAmount()
        {
            decimal b = 0;
            foreach (var item in this)
            {
                if (item.Amount < item.Product.MinAmountForBonus) continue;
                b += item.Amount;
            }
            return b;
        }

        protected override void InsertItem(int index, InvoiceDetail item)
        {
            InvoiceDetail exists = null;
            int row = -1;

            for (int i = 0; i < Count; i++)
            {
                var curr = this[i];
                if (curr.Product.Barcode == item.Product.Barcode && !curr.IsDeleted && !curr.IsGift)
                {
                    exists = curr;
                    row = i; break;
                }
            }

            if (exists == null || exists.IsGift || exists.IsDeleted)
            {
                base.InsertItem(index, item);
                row = Count - 1;
            }
            else exists.Quantity += item.Quantity;

            DetailChanged?.Invoke(row);
        }
    }
}
