using CashExpert.CommonUI.Views.Abstract;
using CashExpert.CommonUI.Views.Shared;
using CashExpert.Core.Domain.Entities;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Controls;
using DevExpress.XtraLayout;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CashExpert.CommonUI.Views
{
    public partial class FormCustomerListTouch : BaseView, ICustomerListView
    {
        Customer _customer;
        Task<IEnumerable<Customer>> modelRetrieverFunction;

        public event ViewClosedEventHandler ViewClosed;

        public FormCustomerListTouch()
        {
            InitializeComponent();
        }

        private async void Loaded(object sender, EventArgs e)
        {
            gx.ShowLoadingPanel();
            gridControl1.DataSource = await modelRetrieverFunction;
            gx.HideLoadingPanel();

            try
            {
                var search = gridControl1.Controls.OfType<FindControl>().First();
                var layout = search.Controls.OfType<LayoutControl>().First();
                var findPanel = layout.Controls.OfType<MRUEdit>().First();
                findPanel.Select();
            }
            catch { }
        }

        private void ButtonsClick(object sender, EventArgs e)
        {
            //SimpleButton btn = sender as SimpleButton;
            //if (btn == btnOk && gx.FocusedRowHandle >= 0)
            //    _customer = (Customer)gx.GetRow(gx.FocusedRowHandle);
            //Close();
        }

        public void ShowView(Task<IEnumerable<Customer>> modelRetrieverFunction)
        {
            this.modelRetrieverFunction = modelRetrieverFunction;
            ShowDialog();
        }

        public void CloseView()
        {
            Close();
        }

        public void ShowView(IEnumerable<Customer> model)
        {
            
        }
    }
}
