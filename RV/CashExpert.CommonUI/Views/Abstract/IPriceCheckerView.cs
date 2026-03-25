using CashExpert.Core.Domain.Entities;

namespace CashExpert.CommonUI.Views.Abstract
{
    //Created by Tamerlan Rustambeyli, 5/25/2018 5:14:12 PM
    public interface IPriceCheckerView : IView
    {
        event StringSelectionEventHandler ObjectScanned;
        void ShowView();
        void SetProduct(Product product);
    }
}
