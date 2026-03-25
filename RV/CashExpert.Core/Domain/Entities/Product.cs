namespace CashExpert.Core.Domain.Entities
{
    //Created by Tamerlan Rustambeyli, 5/4/2018 5:22:48 PM
    public class Product
    {
        public int ID { get; set; }
        public string Barcode { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public decimal DiscountPercent { get; set; }
        public bool AllowDiscount { get; set; }
        public bool DiscountOnlyCustomers { get; set; }
        public decimal MinAmountForBonus { get; set; }
    }
}
