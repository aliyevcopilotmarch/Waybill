using CashExpert.Core.Domain.Entities;

namespace CashExpert.Core.Domain.Abstract
{
    //Created by Tamerlan Rustambeyli, 5/7/2018 1:16:26 PM
    public interface IDiscountForAmountRepository : IRepository<DiscountForAmount>
    {
        DiscountForAmount GetDiscountByAmount(decimal amount);
    }
}
