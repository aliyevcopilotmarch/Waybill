using CashExpert.Core.Domain.Entities;
using CashExpert.WindowsUI.Commands;
using CashExpert.WindowsUI.Commands.UserCommands;
using DevExpress.XtraGrid;
using System;

namespace CashExpert.WindowsUI.Views.Abstract
{
    //Created by Tamerlan Rustambeyli, 5/28/2018 10:48:35 AM
    public enum InvoiceMenu
    {
        NewSelling,
        NewReturn,
        CloseShift,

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
        MenuExit,
        ScanBarcode
    }

    public delegate void CommandExecutionEventHandler(BaseCommand command);
    public delegate void BarcodeScannedEventHandler(string barcode, long completionMilliSeconds);

    public interface IInvoiceView: IConfigurationChangeListener
    {
        event CommandExecutionEventHandler InvoiceCreationButtonClicked;
        event CommandExecutionEventHandler InvoiceButtonClicked;
        event CommandExecutionEventHandler RowButtonClicked;
        event CommandExecutionEventHandler UserButtonClicked;
        event BarcodeScannedEventHandler BarcodeScanned;
        event Action ViewLoaded;

        void RefreshDisplay(Invoice invoice);
        void SetSuspendedInvoiceCount(int count);
        void SetCommand(InvoiceMenu menu, object command);
        void SetRowIndex(int x);

        InvoiceDetail GetCurrentRow();
        GridControl GetGridControl();
        void ShowView();
    }
}
