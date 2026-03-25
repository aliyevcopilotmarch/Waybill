using System.Collections.Generic;
using System.Threading.Tasks;

namespace CashExpert.Core.Domain.Abstract
{
    //Created by Tamerlan Rustambeyli, 5/5/2018 11:18:51 AM
    public interface IRepository<T>
    {
        Task<IEnumerable<T>> GetAllAsync();
        T FindById(object id);
    }
}
