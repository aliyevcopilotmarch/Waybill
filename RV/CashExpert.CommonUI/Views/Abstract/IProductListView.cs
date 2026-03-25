using CashExpert.Core.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CashExpert.CommonUI.Views.Abstract
{
    //Created by Tamerlan Rustambeyli, 5/28/2018 10:01:07 AM
    public delegate void ProductSelectedEventHandler(Product p);

    public interface IProductListView : IView
    {
        Product ShowView(Task<IEnumerable<Product>> getListFunction);
    }
}
