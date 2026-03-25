using CashExpert.CommonUI.Views.Abstract;

namespace CashExpert.CommonUI.Controllers
{
    //Created by Tamerlan Rustambeyli, 5/25/2018 4:58:21 PM
    public class CustomerController : BaseController
    {
        ICustomerListView view;
        public CustomerController(ICustomerListView view)
        {
            this.view = view;
        }

        public void ShowView()
        {
            view.ShowView(DB.CustomerRepository.GetAllAsync());
        }
    }
}
