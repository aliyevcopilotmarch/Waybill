using System.Collections.Generic;

namespace CashExpert.Core.Domain.Entities
{
    //Created by Tamerlan Rustambeyli, 5/14/2018 2:58:53 PM
    public class ShortcutGroup
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public IList<ShortcutItem> Items { set; get; }
    }
}
