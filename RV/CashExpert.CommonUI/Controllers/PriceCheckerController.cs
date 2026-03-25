using CashExpert.CommonUI.Views.Abstract;
using System;

namespace CashExpert.CommonUI.Controllers
{
    //Created by Tamerlan Rustambeyli, 5/28/2018 9:53:31 AM
    public class PriceCheckerController : BaseController, IDisposable
    {
        IPriceCheckerView view;
        public PriceCheckerController(IPriceCheckerView view)
        {
            this.view = view;
            view.ObjectScanned += ObjectScanned;
        }
        public void ShowView()
        {
            view.ShowView();
        }

        public void Dispose()
        {
            view.Dispose();
        }

        private void ObjectScanned(string barcode)
        {
            view.SetProduct(DB.ProductRepository.FindByBarcode(barcode));
        }
    }
}
