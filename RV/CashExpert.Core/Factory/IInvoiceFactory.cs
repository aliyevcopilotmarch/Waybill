using CashExpert.Core.Domain.Abstract;
using CashExpert.Core.Domain.Entities;

namespace CashExpert.Core.Factory
{
    //Created by Tamerlan Rustambeyli, 5/8/2018 11:10:07 AM
    public interface IInvoiceFactory
    {
        Invoice CreateFromType(InvoiceTypes type, IUnitOfWork db);
    }
}
