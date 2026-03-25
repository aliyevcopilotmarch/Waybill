using CashExpert.Core.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CashExpert.CommonUI.Views.Abstract
{
    //Created by Tamerlan Rustambeyli, 5/25/2018 4:39:34 PM
    public interface ICustomerListView : IView
    {
        void ShowView(IEnumerable<Customer> model);
        void ShowView(Task<IEnumerable<Customer>> model);
    }
}
