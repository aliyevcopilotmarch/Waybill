using CashExpert.Core.Business;

namespace CashExpert.Core.Domain.Entities
{
    //Created by Tamerlan Rustambeyli, 5/7/2018 4:19:56 PM
    public class Selling : Invoice
    {
        public Selling():base()
        {

        }
        public Selling(IDiscountCalculatorAlgorithm algorithm) : base(algorithm)
        {
        }

        public override InvoiceTypes Type => InvoiceTypes.Selling;
        public override int BonusPrefix => +1;
        //public override string Name => "Satış";
        public override string Name => "გაყიდვა";
    }

    public class Return : Invoice
    {
        public Return() : base()
        {

        }
        public Return(IDiscountCalculatorAlgorithm algorithm) : base(algorithm)
        {

        }

        public override InvoiceTypes Type => InvoiceTypes.Return;
        public override int BonusPrefix => -1;
        //public override string Name => "Qaytarma";
        public override string Name => "დაბრუნება";

    }
}
