namespace CashExpert.WindowsUI.Models
{
    //Created by Tamerlan Rustambeyli, 5/17/2018 3:21:54 PM

    public enum DisplayMenus
    {
        NewSelling,
        NewReturn, 

        MenuChangeQuantity,
        MenuGiftRow,
        MenuRemoveRow,
        MenuChangePrice,

        MenuAddProduct,
        MenuFastSelection,
        MenuSuspendInvoice,
        MenuRecoverSuspendedInvoice,
        MenuCancelDocument,
        MenuCalculateRemainder,
        MenuAddManualDiscount,
        MenuAddBonusCard,

        MenuCheckPrice,
        MenuOpenInvoices,
        MenuOpenCustomerList,
        MenuRecoverInvoices,
        MenuSessionReport,
        MenuPrintLast,
        MenuSettings,
        MenuExit
    }

    public class MenuConfig
    {
        public string MenuName { get; set; }
        public string MenuText { get; set; }
        public ShortcutKey Shortcut { get; set; }
        public bool Visible { get; set; } = true;
    }
}
