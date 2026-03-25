using CashExpert.CommonUI.Views.Abstract;
using CashExpert.Core.Domain.Entities;
using System;

namespace CashExpert.CommonUI.Controllers
{
    //Created by Tamerlan Rustambeyli, 5/25/2018 5:18:52 PM
    public class FastGoodSelectionController : BaseController, IDisposable
    {
        IFastGoodSelectionView view;
        Product p;
        public FastGoodSelectionController(IFastGoodSelectionView view)
        {
            this.view = view;
        }

        public Product GetProduct()
        {
            var ss = view.ShowView(DB.ShortcutProductRepository.GetAllAsync());
            if (ss.IsEmpty()) return null;
            return DB.ProductRepository.FindByBarcode(ss);
        }

        public void Dispose()
        {
            view.Dispose();
        }
    }
}
