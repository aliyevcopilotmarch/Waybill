using System;

namespace CashExpert.Core.Domain.Entities
{
    //Created by Tamerlan Rustambeyli, 5/4/2018 5:17:00 PM
    public class Customer
    {
        public int ID { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public decimal InitialBonusScore { get; set; }
        public string BonusCardNumber { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal MinAmountForBonus { get; set; }
        public string DiscountCalculationPattern { get; set; }

        public bool ConsiderDiscountForAmount()
        {
            return !DiscountCalculationPattern.IsEmpty() && DiscountCalculationPattern.ToLower().Contains("@a");
        }
    }
}
