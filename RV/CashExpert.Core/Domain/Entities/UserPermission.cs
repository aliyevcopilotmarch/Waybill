namespace CashExpert.Core.Domain.Entities
{
    //Created by Tamerlan Rustambeyli, 5/7/2018 3:10:48 PM
    public class UserPermission
    {
        public InvoiceTypes Invoice { get; set; }
        public bool CanCreate { get; set; }
        public bool CanCancel { get; set; }
        public bool CanSuspend { get; set; }
        public bool CanApplyManualDiscount { get; set; }
        public bool CanDecreaseQuantity { get; set; }
        public bool CanChangePrice { get; set; }
        public bool CanGiftRow { get; set; }
        public bool CanAcceptDiscountCard { get; set; }
        public bool CanAddWeightProduct { get; set; }
        public bool CanAddCountProduct { get; set; }
    }
}
