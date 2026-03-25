using CashExpert.CommonUI.Views.Abstract;
using CashExpert.WindowsUI.Models;

namespace CashExpert.WindowsUI.Views.Abstract
{
    //Created by Tamerlan Rustambeyli, 5/29/2018 3:54:15 PM
    public interface IRemainderCalculatorView : IView
    {
        Payment ShowView(decimal amount);
    }
}
