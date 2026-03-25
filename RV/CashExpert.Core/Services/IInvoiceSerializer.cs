using CashExpert.Core.Domain.Entities;

namespace CashExpert.Core.Services
{
    //Created by Tamerlan Rustambeyli, 5/16/2018 2:55:15 PM
    public interface IInvoiceSerializer
    {
        void Serialize(Invoice inv);
    }
}
