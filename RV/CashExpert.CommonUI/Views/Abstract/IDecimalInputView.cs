namespace CashExpert.CommonUI.Views.Abstract
{
    //Created by Tamerlan Rustambeyli, 5/25/2018 4:52:31 PM
    public interface IDecimalInputView : IView
    {
        decimal? ShowView(int decimalPlaces, decimal currentValue, string caption, decimal min = 0.1M, decimal max = 9999999);
    }
}
