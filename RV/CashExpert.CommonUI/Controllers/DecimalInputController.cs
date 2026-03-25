using CashExpert.CommonUI.Views.Abstract;
using System;

namespace CashExpert.CommonUI.Controllers
{
    //Created by Tamerlan Rustambeyli, 5/25/2018 5:00:46 PM
    public class DecimalInputController : BaseController, IDisposable
    {
        IDecimalInputView view;
        public DecimalInputController(IDecimalInputView view)
        {
            this.view = view;
        }

        public void Dispose()
        {
            view.Dispose();
        }

        public decimal? ShowView(int decimalPlaces, decimal currentValue, string caption, decimal min = 0.1M, decimal max = 9999999)
        {
            return view.ShowView(decimalPlaces, currentValue, caption, min, max);
        }
    }
}
