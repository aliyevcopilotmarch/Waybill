using CashExpert.Core.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CashExpert.CommonUI.Views.Abstract
{
    //Created by Tamerlan Rustambeyli, 5/28/2018 10:32:38 AM
    public interface ISuspendedInvoiceView : IView
    {
        Invoice GetInvoice(Task<IEnumerable<Invoice>> func);
    }
}
