using CashExpert.Core.Domain.Entities;

namespace CashExpert.Core.Domain.Abstract
{
    //Created by Tamerlan Rustambeyli, 5/7/2018 12:41:34 PM
    public interface ICustomerRepository : IRepository<Customer>
    {
        Customer FindByCardNumber(string card);
    }
}
