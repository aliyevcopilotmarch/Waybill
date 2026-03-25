using CashExpert.CommonUI.Views.Shared;
using CashExpert.Core.Domain.Entities;
using CashExpert.WindowsUI.Commands.InvoiceCommand;
using CashExpert.WindowsUI.Commands.RowCommands;
using CashExpert.WindowsUI.Commands.UserCommands;
using CashExpert.WindowsUI.Configuration;
using CashExpert.WindowsUI.Controls.AdminTabs;
using CashExpert.WindowsUI.HelpersAndExtensions;
using CashExpert.WindowsUI.Models;
using CashExpert.WindowsUI.Views.Abstract;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CashExpert.WindowsUI.Views
{
    public partial class FormCrudInvoiceTouch : BaseView, IInvoiceView
    {
        int _index;
        public event CommandExecutionEventHandler InvoiceButtonClicked;
        public event CommandExecutionEventHandler RowButtonClicked;
        public event CommandExecutionEventHandler UserButtonClicked;
        public event CommandExecutionEventHandler InvoiceCreationButtonClicked;
        public event BarcodeScannedEventHandler BarcodeScanned;
        public event Action ViewLoaded;

        Timer timer; 

        public FormCrudInvoiceTouch()
        {
            InitializeComponent();

            new GridHelper(gv, "GridConfig.xml");
           DevExpress.XtraEditors.WindowsFormsSettings.DefaultFont = new Font("Tahoma", 10);
          //  DevExpress.XtraEditors.WindowsFormsSettings.DefaultMenuFont = new Font("Tahoma", 11);
            //lblUsername.Text = "Kassir: " + Program.CurrentUser.Fullname;
            lblUsername.Text = "მოლარე: " + Program.CurrentUser.Fullname;

            
            this.AcceptButton = btnTrigSearch;

            ApplySettings();

            UcSettingsUI.ribbon = ribbonControl1;
            ribbonControl1.Manager.UseF10KeyForMenu = false;

            timer = new Timer();
            timer.Interval = 1000;
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            labelControl3.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
        }


        //Events
        private void CreateInvoiceMenuItemsClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var x = e.Item;
            CreateInvoiceCommandBase command = (CreateInvoiceCommandBase)x.Tag;
            InvoiceCreationButtonClicked?.Invoke(command);
        }
        private void InvoiceMenuItemsClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            InvoiceCommandBase command = (InvoiceCommandBase)e.Item.Tag;
            InvoiceButtonClicked?.Invoke(command);
        }
        private void RowMenuItemsClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            int x = gv.FocusedRowHandle;
            if (x < 0) return;
            InvoiceDetail det = ((InvoiceDetailModel)gv.GetRow(x)).Detail;

            RowCommandBase cmd = (RowCommandBase)e.Item.Tag;
            RowButtonClicked?.Invoke(cmd);
        }
        private void UserMenuItemsClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            UserCommandBase cmd = (UserCommandBase)e.Item.Tag;
            if (cmd == null)
            {
                //Warning("Düymə üçün əməliyyat təyin olunmayıb");
                Warning("ოპერაციის ღილაკი არ არის");
                return;
            }

            UserButtonClicked?.Invoke(cmd);
        }
        private void ObjectScanned(string barcode, long completionMilliSeconds)
        {
            //BarcodeScanCommand cmd = (BarcodeScanCommand)ucBarcodeControl1.Tag;
            //if (cmd.Execute(CurrentInvoice, barcode, completionMilliSeconds, gc))
            //RefreshDisplay();
            //else ucBarcodeControl1.FocusBarcode();
            BarcodeScanned?.Invoke(barcode, completionMilliSeconds);
            ucBarcodeControl1.FocusBarcode();
        }
        private void FormLoaded(object sender, EventArgs e)
        {
            ucBarcodeControl1.FocusBarcode();

            menuNewSelling.PerformClick();
            ViewLoaded?.Invoke();
        }
        private void ChangeSkin(object sender, DevExpress.XtraBars.Ribbon.GalleryItemClickEventArgs e)
        {
            UISettings.Get().Theme = e.Item.Tag.ToString();
            UISettings.Get().Save();
        }
        private void FormIsClosed(object sender, FormClosedEventArgs e)
        {
            var s = UISettings.Get();
            s.HorizontalSplitterPosition = splitterRight.SplitterPosition;
            s.VerticalSplitterPosition = splitterMain.SplitterPosition;
            s.Save();
        }

        public void ApplySettings()
        {
            var s = Configuration.Settings.Get();
            gv.Appearance.Row.Font = s.SettingsGrid.LineFont;
            gv.OptionsMenu.EnableColumnMenu = s.SettingsGrid.AllowContextMenu;

            splitterMain.SplitterPosition = s.SettingsUI.VerticalSplitterPosition;
            splitterRight.SplitterPosition = s.SettingsUI.HorizontalSplitterPosition;

            MenuHelper.ApplyConfiguration(ribbonControl1, s.SettingsUI.MenuConfiguration);
        }
        
        public Invoice CurrentInvoice { get; private set; }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Up:
                case Keys.PageUp: gv.MovePrev(); break;
                case Keys.Down:
                case Keys.PageDown: gv.MoveNext(); break;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }


        public void RefreshDisplay(Invoice invoice)
        {
            CurrentInvoice = invoice;

            var rs = CurrentInvoice.Result;
            gc.DataSource = CurrentInvoice.Details.Select(x => new InvoiceDetailModel(x));

            lblInvoiceName.Text = CurrentInvoice.Name.ToUpper();
           


            lblTotalAmountWithoutDiscunt.Text = rs.AmountWithoutDiscount.ToDecimalString();
            
            //lblDiscount.Text = string.Format("{0:N2}, {1:N}%", rs.TotalDiscountAmount, Math.Round(rs.TotalDiscountPercent));
            lblDiscount.Text = string.Format("{0:N2}, {1:N2}%", rs.TotalDiscountAmount, rs.TotalDiscountPercent);
            lblFinalAmount.Text = rs.FinalAmount.ToDecimalString();

            //gv.TopRowIndex = _index;
            //gv.FocusedRowHandle = _index;

            var cust = CurrentInvoice.Customer;
            ucBonusInfo.Visible = cust != null;
            if (cust != null) ucBonusInfo.SetInvoice(CurrentInvoice);

            ucBarcodeControl1.FocusBarcode();

            //gv.FocusedRowHandle = _index;
        }
        public void SetCommand(InvoiceMenu menu, object command)
        {
            switch(menu)
            {
                case InvoiceMenu.CloseShift: menuCloseShift.Tag = command; break;
                case InvoiceMenu.MenuAddBonusCard: menuAddBonusCard.Tag = command; break;
                case InvoiceMenu.MenuAddManualDiscount: menuAddManualDiscount.Tag = command; break;
                case InvoiceMenu.MenuAddProduct: menuAddProduct.Tag = command; break;
                case InvoiceMenu.MenuCalculateRemainder: menuCalculateRemainder.Tag = command; break;
                case InvoiceMenu.MenuCancelDocument: menuCancelDocument.Tag = command; break;
                case InvoiceMenu.MenuChangePrice: menuChangePrice.Tag = command; break;
                case InvoiceMenu.MenuChangeQuantity: menuChangeQuantity.Tag = command; break;
                case InvoiceMenu.MenuCheckPrice: menuCheckPrice.Tag = command; break;
                case InvoiceMenu.MenuExit: menuExit.Tag = command; break;
                case InvoiceMenu.MenuFastSelection: menuFastSelection.Tag = command; break;
                case InvoiceMenu.MenuGiftRow: menuGiftRow.Tag = command; break;
                case InvoiceMenu.MenuOpenCustomerList: menuShowCustomers.Tag = command; break;
                case InvoiceMenu.MenuOpenInvoices: menuOpenInvoices.Tag = command; break;
                case InvoiceMenu.MenuPrintLast: menuPrintLastInv.Tag = command; break;
                case InvoiceMenu.MenuRecoverInvoices: menuRecoverInvoices.Tag = command; break;
                case InvoiceMenu.MenuRecoverSuspendedInvoice: menuShowSuspendedInvoices.Tag = command; break;
                case InvoiceMenu.MenuRemoveRow: menuRemoveRow.Tag = command; break;
                case InvoiceMenu.MenuSessionReport: menuSessionReport.Tag = command; break;
                case InvoiceMenu.MenuSettings: menuOpenSettings.Tag = command; break;
                case InvoiceMenu.MenuSuspendInvoice: menuSuspendInvoice.Tag = command; break;
                case InvoiceMenu.NewReturn: menuNewReturn.Tag = command; break;
                case InvoiceMenu.NewSelling: menuNewSelling.Tag = command; break;
                case InvoiceMenu.ScanBarcode: ucBarcodeControl1.Tag = command; break;
            }
        }
        public void SetSuspendedInvoiceCount(int count)
        {
            lblNotification.Text = count > 0 ? count + " sayda sənəd gözləmədədir" : null;
        }
        public void SetRowIndex(int x)
        {
            _index = x;
            gv.FocusedRowHandle = x;
        }

        public void ShowView()
        {
            ShowDialog();
        }
        public InvoiceDetail GetCurrentRow()
        {
            return ((InvoiceDetailModel)gv.GetRow(gv.FocusedRowHandle)).Detail;
        }
        public GridControl GetGridControl()
        {
            return gc;
        }


        //Touch
        private void TrigSearch(object sender, EventArgs e)
        {
            ucBarcodeControl1.SearchBarcode();
            ucBarcodeControl1.FocusBarcode();
        }
        private void ShowHideNumpad(object sender, EventArgs e)
        {
            ucTouchNumpad1.Visible = chkShowHideNumpad.Checked;
            ucBarcodeControl1.FocusBarcode();
        }
        private void MoveFocusedRow(object sender, EventArgs e)
        {
            SimpleButton btn = sender as SimpleButton;

            if (btn == btnTop) gv.MovePrev();
            else if (btn == btnDown) gv.MoveNext();
        }

        private void PrintAndSave(object sender, EventArgs e)
        {
            CreateSellingCommand cmd = (CreateSellingCommand)menuNewSelling.Tag;
            cmd.Execute(false);
        }

        private void ribbonControl1_Click(object sender, EventArgs e)
        {

        }

    
    }
}




