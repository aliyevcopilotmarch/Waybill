using System;

namespace CashExpert.CommonUI.Views.Abstract
{
    //Created by Tamerlan Rustambeyli, 5/25/2018 11:15:10 AM
    public delegate void ViewClosedEventHandler();

    public interface IView : IDisposable
    {
        event ViewClosedEventHandler ViewClosed;
        void CloseView();
    }
}
