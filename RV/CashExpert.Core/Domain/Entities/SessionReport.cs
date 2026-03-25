namespace CashExpert.Core.Domain.Entities
{
    //Created by Tamerlan Rustambeyli, 5/21/2018 4:36:37 PM
    public class SessionReport
    {
        public decimal SellingSum { get; set; }
        public int SellingCount { get; set; }

        public decimal ReturnSum { get; set; }
        public int ReturnCount { get; set; }

        public decimal CancelledSum { get; set; }
        public int CancelledCount { get; set; }

        public decimal BankSellingSum { get; set; }

        public decimal TotalDebt { get { return SellingSum  - ReturnSum; } }
        public int TotalCount { get { return SellingCount + ReturnCount + CancelledCount ; } }

        public int DeletedRowCount { get; set; }
    }
}
