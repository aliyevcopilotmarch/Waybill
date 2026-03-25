using CashExpert.Core.Domain.Entities;
using System.Threading.Tasks;

namespace CashExpert.Core.Domain.Abstract
{
    //Created by Tamerlan Rustambeyli, 5/19/2018 4:22:00 PM
    public interface ILogRepository : IRepository<ActionLog>
    {
        Task SaveLogAsync(ActionLog log);
    }
}
