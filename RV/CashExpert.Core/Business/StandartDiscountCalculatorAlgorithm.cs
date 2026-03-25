using CashExpert.Core.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CashExpert.Core.Business
{
    //Created by Tamerlan Rustambeyli, 5/8/2018 11:09:18 AM
    public class StandartDiscountCalculatorAlgorithm : IDiscountCalculatorAlgorithm
    {
        //IUnitOfWork db;
        public int requestCount = 0;
        Invoice invoice;
        public StandartDiscountCalculatorAlgorithm(Invoice invoice)
        {
            this.invoice = invoice;
        }


        public decimal GetTotalDiscountPercentForRow(InvoiceDetail row)
        {
            requestCount++;
            var manual = row.Invoice.ManualDiscountPercent;

            //1. Customer exists
            var c = row.Invoice.Customer;
            if (c != null) 
            {
                if (c.DiscountCalculationPattern.IsEmpty()) return 0;
                return GetDiscountForCustomer(row) + manual;
            }
            
            var productDiscount = row.Product.DiscountPercent;
            productDiscount = row.Product.DiscountOnlyCustomers && row.Invoice.Customer == null ? 0 : productDiscount;

            var discForAmount = row.Invoice.DiscountForAmount;

            var customerDiscount = row.Invoice.Customer?.DiscountPercent ?? 0;

            return productDiscount + manual + discForAmount;
        }
        public decimal CalculateDiscountForAmount(DiscountForAmount d)
        {
            if (d == null) return 0;
            if (d.ApplyOnlyCustomers && invoice.Customer == null) return 0;
            //if (d.ApplyOnlyCustomers && invoice.Customer != null && !invoice.Customer.DiscountCalculationPattern.ToLower().Contains("@a")) return 0;
            return d.DiscountPercent;
        }


        private decimal GetDiscountForCustomer(InvoiceDetail det)
        {
            List<decimal> values = new List<decimal>();
            string pattern = det.Invoice.Customer.DiscountCalculationPattern.ToLower();

            if (pattern.Contains("@c")) values.Add(det.Invoice.Customer.DiscountPercent);
            if (pattern.Contains("@p")) values.Add(det.Product.DiscountPercent);
            if (pattern.Contains("@a")) values.Add(det.Invoice.DiscountForAmount);

            if (pattern.Contains("min")) return values.Min();
            if (pattern.Contains("max")) return values.Max();
            if (pattern.Contains("sum")) return values.Sum();
            return 0;
        }
    }
}
