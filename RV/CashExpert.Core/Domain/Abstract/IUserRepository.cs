using CashExpert.Core.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CashExpert.Core.Domain.Abstract
{
    //Created by Tamerlan Rustambeyli, 5/7/2018 2:52:51 PM
    public interface IUserRepository : IRepository<User>
    {
        User FindByUsername(string username, string password);
        User FindbyBarcode(string barcode);
        Task<IEnumerable<string>> GetUserNamesAsync();
    }
}
