using CashExpert.CommonUI.Controllers;
using CashExpert.WindowsUI.Models;
using CashExpert.WindowsUI.Views.Abstract;
using System;

namespace CashExpert.WindowsUI.Controllers
{
    //Created by Tamerlan Rustambeyli, 5/29/2018 3:55:12 PM
    public class RemainderCalculatorController : BaseController, IDisposable
    {
        IRemainderCalculatorView view;
        public RemainderCalculatorController(IRemainderCalculatorView view)
        {
            this.view = view;
        }

        public void Dispose()
        {
            view.Dispose();
        }

        public Payment GetPayment(decimal amount)
        {
            return view.ShowView(amount);
        }
    }
}
