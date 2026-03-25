using CashExpert.Core.Domain.Entities;

namespace CashExpert.Core.Domain.Abstract
{
    //Created by Tamerlan Rustambeyli, 5/5/2018 11:18:04 AM
    public interface IUnitOfWork
    {
        IProductRepository ProductRepository { get; }
        ICustomerRepository CustomerRepository { get; }
        IDiscountForAmountRepository DiscountForAmountRepository { get; }
        IUserRepository UserRepository { get; }
        IInvoiceRepository InvoiceRepository { get; }
        IShortcutProductRepository ShortcutProductRepository { get; }
        ILogRepository LogRepository { get; }
        Settings Settings { get; }

        void EraseDatabase();
        void SaveChanges();
    }
}
