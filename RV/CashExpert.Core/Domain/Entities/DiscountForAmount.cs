namespace CashExpert.Core.Domain.Entities
{
    //Created by Tamerlan Rustambeyli, 5/4/2018 5:21:58 PM
    public class DiscountForAmount
    {
        public decimal Amount { get; set; }
        public decimal DiscountPercent { get; set; }
        public bool ApplyOnlyCustomers { get; set; }
    }
}
