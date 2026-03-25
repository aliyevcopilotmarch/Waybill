using CashExpert.CommonUI.Views.Abstract;
using CashExpert.Core.Domain.Entities;

namespace CashExpert.CommonUI.Controllers
{
    //Created by Tamerlan Rustambeyli, 5/28/2018 10:06:06 AM
    public class ProductListController : BaseController
    {
        IProductListView view;
        Product p;

        public ProductListController(IProductListView view)
        {
            this.view = view;
        }

        public Product GetProduct()
        {
            return view.ShowView(DB.ProductRepository.GetAllAsync());
        }
    }
}
