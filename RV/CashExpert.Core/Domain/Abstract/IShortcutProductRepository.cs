using CashExpert.Core.Domain.Entities;
using System.Collections.Generic;

namespace CashExpert.Core.Domain.Abstract
{
    //Created by Tamerlan Rustambeyli, 5/14/2018 3:01:58 PM
    public interface IShortcutProductRepository : IRepository<ShortcutGroup>
    {
        IEnumerable<ShortcutGroup> GetAll();
    }
}
