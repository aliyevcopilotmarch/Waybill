using CashExpert.Core.Domain.Entities;
using System.Collections.Generic;

namespace CashExpert.Core.Domain.Abstract
{
    //Created by Tamerlan Rustambeyli, 5/5/2018 11:18:33 AM
    public interface IProductRepository : IRepository<Product>
    {
        Product FindByBarcode(string barcode);
        IEnumerable<Product> GetAll();
    }
}
