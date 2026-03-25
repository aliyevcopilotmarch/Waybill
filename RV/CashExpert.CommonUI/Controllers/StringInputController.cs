using CashExpert.CommonUI.Views.Abstract;
using System;

namespace CashExpert.CommonUI.Controllers
{
    //Created by Tamerlan Rustambeyli, 5/28/2018 10:29:07 AM
    public class StringInputController : BaseController, IDisposable
    {
        IStringInputView view;
        public StringInputController(IStringInputView view)
        {
            this.view = view;
        }

        public void Dispose()
        {
            view.Dispose();
        }

        public string GetString(string caption, string defaultValue, bool acceptEmpty, bool useSystemPasswordChar = false)
        {
            return view.GetString(caption, defaultValue, acceptEmpty, useSystemPasswordChar);
        }
    }
}
