using CashExpert.Core.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CashExpert.CommonUI.Views.Abstract
{
    //Created by Tamerlan Rustambeyli, 5/25/2018 5:03:51 PM

    public delegate void StringSelectionEventHandler(string barcode);

    public interface IFastGoodSelectionView : IView
    {
        string ShowView(Task<IEnumerable<ShortcutGroup>> groups);
    }
}