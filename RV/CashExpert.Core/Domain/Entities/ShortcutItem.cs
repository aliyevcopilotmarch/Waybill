namespace CashExpert.Core.Domain.Entities
{
    public class ShortcutItem
    {
        public ShortcutItem(ShortcutGroup group)
        {
            Group = group;
        }

        public string ProductName { get; set; }
        public string Barcode { get; set; }
        public char KeyChar { get; set; }
        public ShortcutGroup Group { get; set; }
    }
}
