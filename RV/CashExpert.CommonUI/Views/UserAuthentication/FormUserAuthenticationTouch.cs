using CashExpert.CommonUI.Views.Abstract;
using CashExpert.CommonUI.Views.Shared;
using CashExpert.Core.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CashExpert.CommonUI.Views
{
    public partial class FormUserAuthenticationTouch : BaseView, IUserAuthenticationView
    {
        public event AuthenticationRequestedByUsernameEventHandler AuthenticationRequestedByUsername;
        public event AuthenticationRequestedByBarcodeEventHandler AuthenticationRequestedByBarcode;
        public event ViewClosedEventHandler ViewClosed;

        public FormUserAuthenticationTouch()
        {
            InitializeComponent();
        }

        private void OK(object sender, EventArgs e)
        {
            if (tabPane1.SelectedPage == tab1 && AuthenticationRequestedByUsername != null)
            {
                AuthenticationRequestedByUsername(txtUsername.Text, txtPassword.Text);
            }
            else AuthenticationRequestedByBarcode?.Invoke(txtBarcode.Text, txtBarcode.ElapsedTime);
        }
        private void MethodChanged(object sender, DevExpress.XtraBars.Navigation.SelectedPageChangedEventArgs e)
        {
            if (e.Page == tab1) txtUsername.Select();
            else txtBarcode.Select();
        }
        private void KeyPressed(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            switch(e.KeyCode)
            {
                case System.Windows.Forms.Keys.F1: tabPane1.SelectedPage = tab1; break;
                case System.Windows.Forms.Keys.F2: tabPane1.SelectedPage = tab2; break;
            }
        }

        public void ShowView(IEnumerable<string> userNames, AuthenticationModes authenticationMode)
        {
            txtUsername.Properties.Items.AddRange(userNames.ToList());
            switch (authenticationMode)
            {
                case AuthenticationModes.UsernamePassword: tabPane1.SelectedPage = tab1; txtUsername.Select(); break;
                case AuthenticationModes.Barcode: tabPane1.SelectedPage = tab2; txtBarcode.Select(); break;
            }

            ShowDialog();
        }
        public void AuthenticationDenined(string message = null)
        {
            Shake();
        }

        public void CloseView()
        {
            Close();
        }

        private void txtUsername_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
