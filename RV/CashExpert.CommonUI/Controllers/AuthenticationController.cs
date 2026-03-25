using CashExpert.CommonUI.Views.Abstract;
using CashExpert.Core.Domain.Entities;
using System;

namespace CashExpert.CommonUI.Controllers
{
    //Created by Tamerlan Rustambeyli, 5/25/2018 11:51:17 AM
    public class AuthenticationController : BaseController, IDisposable
    {
        IUserAuthenticationView view;
        User selected = null;

        public AuthenticationController(IUserAuthenticationView view)
        {
            this.view = view;

            view.AuthenticationRequestedByBarcode += AuthenticationRequestedByBarcode;
            view.AuthenticationRequestedByUsername += AuthenticationRequestedByUsername;
        }

        private void AuthenticationRequestedByUsername(string username, string password)
        {
            selected = DB.UserRepository.FindByUsername(username, password);
            if (selected == null) view.AuthenticationDenined();
            else view.CloseView();
        }

        private void AuthenticationRequestedByBarcode(string barcode, long completionTimeout)
        {
            if(completionTimeout == 0 || completionTimeout > CompletionTimeout)
            {
                view.AuthenticationDenined();
                return;
            }
            selected = DB.UserRepository.FindbyBarcode(barcode);
            if (selected == null) view.AuthenticationDenined();
            else view.CloseView();
        }

        public User GetUser(AuthenticationModes mode)
        {
            view.ShowView(DB.UserRepository.GetUserNamesAsync().Result, mode);
            return selected;
        }

        public void Dispose()
        {
            view.Dispose();
        }

        public long CompletionTimeout { set; get; } = 800;
    }
}
