using CashExpert.CommonUI.Controllers;
using CashExpert.CommonUI.Helpers;
using CashExpert.Core.Business;
using CashExpert.Core.Domain.Entities;
using CashExpert.Core.Factory;
using CashExpert.Core.Log;
using CashExpert.WindowsUI.Commands;
using CashExpert.WindowsUI.Commands.InvoiceCommand;
using CashExpert.WindowsUI.Commands.InvoiceCreationCommand;
using CashExpert.WindowsUI.Commands.RowCommands;
using CashExpert.WindowsUI.Commands.UserCommands;
using CashExpert.WindowsUI.Configuration;
using CashExpert.WindowsUI.HelpersAndExtensions;
using CashExpert.WindowsUI.Tax;
using CashExpert.WindowsUI.Views.Abstract;
using System;

namespace CashExpert.WindowsUI.Controllers
{
    //Created by Tamerlan Rustambeyli, 5/28/2018 11:07:56 AM
    public class InvoiceController : BaseController, IInvoiceCreationListener
    {
        int _currentRowIndex = 0;
        IInvoiceView view;
        BarcodeScanCommand scanCommand;
        TaxManager taxManager;

        public InvoiceController(IInvoiceView view)
        {
            this.view = view;
            scanCommand = new BarcodeScanCommand(this, DB);

            InitCommands();

            view.InvoiceCreationButtonClicked += InvoiceCreationButtonClicked;
            view.InvoiceButtonClicked += InvoiceButtonClicked;
            view.RowButtonClicked += RowButtonClicked;
            view.UserButtonClicked += UserButtonClicked;
            view.BarcodeScanned += BarcodeScanned;
            view.ViewLoaded += ViewLoaded;
            taxManager = new TaxManager();

            taxManager.Operations.InitShift();

            view.ShowView();
        }

        private void ViewLoaded()
        {
            InvoiceHelper.CheckExists(this);
        }

        private void BarcodeScanned(string barcode, long completionMilliSeconds)
        {

            if (scanCommand.Execute(CurrentInvoice, barcode, completionMilliSeconds, view.GetGridControl()))
                Refresh();
        }

        private void UserButtonClicked(BaseCommand command)
        {
            UserCommandBase cmd = command as UserCommandBase;
            cmd.Execute();
        }
        private void RowButtonClicked(BaseCommand command)
        {
            RowCommandBase cmd = command as RowCommandBase;
            int x = cmd.Execute(view.GetCurrentRow());
            if (x >= 0)
            {
                RowIndexChanged(x);
                Refresh();
            }
        }
        private void InvoiceButtonClicked(BaseCommand command)
        {
            InvoiceCommandBase cmd = command as InvoiceCommandBase;
            if (cmd.Execute(CurrentInvoice))
                Refresh();
        }
        private void InvoiceCreationButtonClicked(BaseCommand command)
        {
            CreateInvoiceCommandBase cmd = command as CreateInvoiceCommandBase;
            cmd.Execute();
            Refresh();
        }
        private void RowIndexChanged(int rowIndex)
        {
            _currentRowIndex = rowIndex;
        }

        public bool SetInvoice(Invoice invoice, bool keepType = false, bool printWithoutAsking = false)
        {
            //Check validation here
            if (CurrentInvoice != null && CurrentInvoice.Details.Count > 0)
            {
                CurrentInvoice.CreationDate = DateTime.Now;
                CurrentInvoice.CashMachineID = GeneralSettings.Get().CashMachineID;
                if (CurrentInvoice.CashMachineID <= 0)
                {
                    // Warning("Kassa aparatının nömrəsi təyin olunmayıb!");
                    Warning("სალარო აპარატის ნომერი არ არის მითითებული!");
                    return false;
                }


                if (!CurrentInvoice.Suspended && !CurrentInvoice.Cancelled)
                {

                    bool print = printWithoutAsking;
                    if (!printWithoutAsking)
                    {

                        //  var rs = Question("Çek çap olunsunmu?");
                        var rs = Question("ქსურთ ჩეკის დაბეჭვდა?");

                        if (rs == System.Windows.Forms.DialogResult.Cancel) return false;
                        print = rs == System.Windows.Forms.DialogResult.Yes;
                    }

                    if (print)
                    {
                        if (GeneralSettings.Get().TaxType == TaxType.DProg.ToString())
                        {
                            if (!GeneralSettings.Get().AskOnlyFiscal || CurrentInvoice.Type != InvoiceTypes.Selling)
                            {
                                CurrentInvoice.ReportConfig = ReportSettings.Get().ToPrintConfig();
                                CurrentInvoice.Print();
                            }

                        }
                        else
                        {
                            CurrentInvoice.ReportConfig = ReportSettings.Get().ToPrintConfig();
                            CurrentInvoice.Print();
                        }
                        //demeli eger printer qosuludusa satis xaric butun cekler cixacaq butun variantlarda
                        //eger fiscal yalniz fiscal printer aktivdirse--- satis ancaq fiscaldan cixacaq butun detallari ile
                        //eger yalniz fiscal printer aktiv deyilse---satis adi printerden detallari ile cixacaq eyni zamanda fiscaldan da cem cixacaq
                    }
                }

                try
                {
                    var db = DB;
                    db.InvoiceRepository.Add(CurrentInvoice);
                    db.SaveChanges();
                    InvoiceHelper.ClearTemp();
                    try
                    
                    {
                        if (CurrentInvoice.Type == InvoiceTypes.Selling&&!CurrentInvoice.Cancelled&&!CurrentInvoice.Suspended)
                        {
                            taxManager.Operations.Sale(CurrentInvoice);

                        }
                        else if (CurrentInvoice.Type == InvoiceTypes.Return&&!CurrentInvoice.Cancelled&& !CurrentInvoice.Suspended)
                        {
                            taxManager.Operations.Return(CurrentInvoice);
                        }
                    }
                    catch (Exception e)
                    {
                        ExpertLogger.WriteLogAsync(ExpertLogType.ACTION, e.Message, "invoice catch");

                    }

                }

                //mal siyahisini cap et  ->mal siyahisi cap olunu ->yalniz fiscal dan da cixa biler->hem fiscal hem adi den de cixa biler
                //yalniz fiscal ->bu halda bankla odenisle cash odenisi bir yerde etmek olmur(cunku mal siyahisi cap olunu)..eks halda adi den cek cixir 
                catch (Exception ex)
                {
                    Program.InvoiceSerializer.Serialize(CurrentInvoice);
                    // Warning("Sənədin bazaya yazılması uğursuzdur. Sənəd fayl sisteminə qeyd olundu. Sənədi sonradan bərpa edə bilərsiniz.\n" + ex.Message);
                    Warning("მონაცემთა ბაზაში წერა არ არის წარუმატებელი. დოკუმენტი შენახულია ფაილურ სისტემაში. დოკუმენტის მოგვიანებით აღდგენა შეგიძლიათ.\n");
                }

            }

            if (keepType)
            {
                CurrentInvoice = new StandartInvoiceFactory().CreateFromType(CurrentInvoice.Type, DB);
                PopulateDetailsFrom(invoice);
            }
            else CurrentInvoice = invoice;

            CurrentInvoice.Details.DetailChanged += RowIndexChanged;
            CurrentInvoice.DiscountCalculatorAlgorithm = new StandartDiscountCalculatorAlgorithm(CurrentInvoice);
            Refresh();
            view.SetSuspendedInvoiceCount(DB.InvoiceRepository.GetSuspendedInvoicesCountAsync(Program.CurrentUser.ID).Result);
            return true;
        }

        public Invoice CurrentInvoice { get; private set; }

        public int GetAwaitingInvoiceCount()
        {
            return DB.InvoiceRepository.GetSuspendedInvoicesCount(Program.CurrentUser.ID);
        }

        private void InitCommands()
        {
            view.SetCommand(InvoiceMenu.NewSelling, new CreateSellingCommand(this, DB));
            view.SetCommand(InvoiceMenu.NewReturn, new CreateReturnCommand(this, DB));
            view.SetCommand(InvoiceMenu.CloseShift, new CreateCloseShiftCommand(this, DB));

            //Row commands
            view.SetCommand(InvoiceMenu.MenuChangeQuantity, new ChangeQuantityCommand());
            view.SetCommand(InvoiceMenu.MenuGiftRow, new GiftRowCommand());
            view.SetCommand(InvoiceMenu.MenuRemoveRow, new RemoveProductCommand());
            view.SetCommand(InvoiceMenu.MenuChangePrice, new ChangePriceCommand());

            //Invoice commands
            view.SetCommand(InvoiceMenu.MenuAddProduct, new AddProductCommand());
            view.SetCommand(InvoiceMenu.MenuFastSelection, new AddShortcutProductCommand());
            view.SetCommand(InvoiceMenu.MenuSuspendInvoice, new SuspendInvoiceCommand(new CreateSellingCommand(this, DB)));
            view.SetCommand(InvoiceMenu.MenuRecoverSuspendedInvoice, new RecoverSuspendedInvoiceCommand(this));
            view.SetCommand(InvoiceMenu.MenuCancelDocument, new CancelInvoiceCommand(new CreateSellingCommand(this, DB)));
            view.SetCommand(InvoiceMenu.MenuCalculateRemainder, new CalculateRemainderCommand());
            view.SetCommand(InvoiceMenu.MenuAddManualDiscount, new AddManualDiscountCommand());
            view.SetCommand(InvoiceMenu.MenuAddBonusCard, new AddCustomerCommand(DB));

            //User commands
            view.SetCommand(InvoiceMenu.MenuCheckPrice, new CheckPriceCommand());
            view.SetCommand(InvoiceMenu.MenuOpenCustomerList, new ShowCustomersCommand());
            view.SetCommand(InvoiceMenu.MenuSettings, new ShowSettingsCommand(view));
            view.SetCommand(InvoiceMenu.MenuSessionReport, new SessionReportCommand());
            view.SetCommand(InvoiceMenu.MenuExit, new CloseApplicationCommand(this));
            view.SetCommand(InvoiceMenu.MenuPrintLast, new PrintLastInvoiceCommand(DB));
            view.SetCommand(InvoiceMenu.MenuOpenInvoices, new OpenRemoteViewerCommand());

            //ucBarcodeControl1.Tag = new BarcodeScanCommand(this, DB);

        }
        private void Refresh()
        {
            var d = DB.DiscountForAmountRepository.GetDiscountByAmount(CurrentInvoice.Details.GetAmountWithoutDiscount());
            CurrentInvoice.DiscountForAmount = CurrentInvoice.DiscountCalculatorAlgorithm.CalculateDiscountForAmount(d);

            InvoiceHelper.SaveToTemporary(CurrentInvoice);
            view.RefreshDisplay(CurrentInvoice);
            view.SetRowIndex(_currentRowIndex);
        }

        private void PopulateDetailsFrom(Invoice temp)
        {
            CurrentInvoice.Customer = temp.Customer;
            CurrentInvoice.ManualDiscountPercent = temp.ManualDiscountPercent;
            CurrentInvoice.PaidedAmount = temp.PaidedAmount;
            CurrentInvoice.CashlessPaidedAmount = temp.CashlessPaidedAmount;
            CurrentInvoice.PrintCount = temp.PrintCount;
            CurrentInvoice.TicketCaption = temp.TicketCaption;
            CurrentInvoice.User = Program.CurrentUser;
            CurrentInvoice.Details.Clear();

            foreach (var x in temp.Details)
            {
                InvoiceDetail det = InvoiceDetail.Create(CurrentInvoice, x.Product);
                det.ID = x.ID;
                det.IsDeleted = x.IsDeleted;
                det.IsGift = x.IsGift;
                det.Quantity = x.Quantity;
                det.ScanDate = x.ScanDate;
                CurrentInvoice.Details.Add(det);
            }
        }
    }
}
