using CashExpert.Core.Domain.Entities;

namespace CashExpert.Core.Business
{
    //Created by Tamerlan Rustambeyli, 5/8/2018 11:08:04 AM
    public interface IDiscountCalculatorAlgorithm
    {
        decimal GetTotalDiscountPercentForRow(InvoiceDetail row);

        decimal CalculateDiscountForAmount(DiscountForAmount discount);        
    }
}
