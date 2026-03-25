using CashExpert.Core.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CashExpert.Core.Domain.Abstract
{
    //Created by Tamerlan Rustambeyli, 5/7/2018 4:01:15 PM
    public interface IInvoiceRepository : IRepository<Invoice>
    {
        void Add(Invoice invoice);
        Invoice FindByBarcode(string barcode);
        Task<Invoice> FindByIdAsync(int id);
        Task<IEnumerable<Invoice>> GetSuspendedInvoicesAsync(int userId);
        Task<SessionReport> GetSessionReportAsync(int userId);
        int GetSuspendedInvoicesCount(int user);
        Task<int> GetSuspendedInvoicesCountAsync(int user);
        Invoice GetLastInvoice(int userId);
        int GetAllInvoicesCount();
        void DeleteAllInvoices();
    }
}
