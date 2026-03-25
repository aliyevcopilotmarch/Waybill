using CashExpert.Core.Domain.Entities;
using System.Collections.Generic;

namespace CashExpert.CommonUI.Views.Abstract
{
    public delegate void AuthenticationRequestedByUsernameEventHandler(string username, string password);
    public delegate void AuthenticationRequestedByBarcodeEventHandler(string barcode, long completionTimeout);

    //Created by Tamerlan Rustambeyli, 5/25/2018 11:16:24 AM
    public interface IUserAuthenticationView : IView
    {
        event AuthenticationRequestedByUsernameEventHandler AuthenticationRequestedByUsername;
        event AuthenticationRequestedByBarcodeEventHandler AuthenticationRequestedByBarcode;

        void ShowView(IEnumerable<string> userNames, AuthenticationModes authenticationMode);
        void AuthenticationDenined(string message = null);
    }
}
