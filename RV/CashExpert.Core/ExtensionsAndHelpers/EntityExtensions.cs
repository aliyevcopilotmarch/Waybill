using CashExpert.Core.Domain.Entities;
using System.Linq;
using System.Threading.Tasks;

namespace CashExpert.Core.ExtensionsAndHelpers
{
    //Created by Tamerlan Rustambeyli, 5/12/2018 3:27:23 PM
    public static class EntityExtensions
    {
        public static bool IsWeight(this Product p)
        {
            return Kernel.DB.Settings.WeightGoodPrefixes.Contains(p.Barcode.Substring(0, 2));
        }
        public static bool IsCount(this Product p)
        {
            return Kernel.DB.Settings.CountGoodPrefixes.Contains(p.Barcode.Substring(0, 2));
        }
    }
}
