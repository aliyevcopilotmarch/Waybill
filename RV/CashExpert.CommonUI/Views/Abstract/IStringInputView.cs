using CashExpert.CommonUI.Views.Shared;

namespace CashExpert.CommonUI.Views.Abstract
{
    //Created by Tamerlan Rustambeyli, 5/28/2018 10:26:04 AM
    public interface IStringInputView : IView
    {
        string GetString(string caption, string defaultValue, bool acceptEmpty, bool useSystemPasswordChar = false);
    }
}
