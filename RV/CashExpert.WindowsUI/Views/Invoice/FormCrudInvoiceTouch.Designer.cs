using DevExpress.Utils;
using DevExpress.XtraGrid.Views.Grid;
using System.Drawing;

namespace CashExpert.WindowsUI.Views
{
    partial class FormCrudInvoiceTouch
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        void SetGridFont(GridView view, Font font)
        {
            foreach (AppearanceObject ap in view.Appearance)
                ap.Font = font;
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            DevExpress.XtraEditors.GroupControl groupControl1;
            DevExpress.XtraEditors.GroupControl groupControl2;
            DevExpress.XtraEditors.GroupControl groupControl3;
            DevExpress.XtraEditors.PanelControl panelControl1;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormCrudInvoiceTouch));
            this.lblTotalAmountWithoutDiscunt = new DevExpress.XtraEditors.LabelControl();
            this.lblDiscount = new DevExpress.XtraEditors.LabelControl();
            this.lblFinalAmount = new DevExpress.XtraEditors.LabelControl();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            this.btnDown = new DevExpress.XtraEditors.SimpleButton();
            this.btnTop = new DevExpress.XtraEditors.SimpleButton();
            this.chkShowHideNumpad = new DevExpress.XtraEditors.CheckButton();
            this.btnTrigSearch = new DevExpress.XtraEditors.SimpleButton();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.ucBarcodeControl1 = new CashExpert.CommonUI.Controls.UcBarcodeControl();
            this.lblNotification = new DevExpress.XtraEditors.LabelControl();
            this.lblUsername = new DevExpress.XtraEditors.LabelControl();
            this.ribbonControl1 = new DevExpress.XtraBars.Ribbon.RibbonControl();
            this.menuNewSelling = new DevExpress.XtraBars.BarButtonItem();
            this.menuNewReturn = new DevExpress.XtraBars.BarButtonItem();
            this.menuAddProduct = new DevExpress.XtraBars.BarButtonItem();
            this.menuFastSelection = new DevExpress.XtraBars.BarButtonItem();
            this.menuRemoveRow = new DevExpress.XtraBars.BarButtonItem();
            this.menuGiftRow = new DevExpress.XtraBars.BarButtonItem();
            this.menuChangeQuantity = new DevExpress.XtraBars.BarButtonItem();
            this.menuChangePrice = new DevExpress.XtraBars.BarButtonItem();
            this.menuSuspendInvoice = new DevExpress.XtraBars.BarButtonItem();
            this.menuShowSuspendedInvoices = new DevExpress.XtraBars.BarButtonItem();
            this.menuCancelDocument = new DevExpress.XtraBars.BarButtonItem();
            this.menuCalculateRemainder = new DevExpress.XtraBars.BarButtonItem();
            this.menuAddManualDiscount = new DevExpress.XtraBars.BarButtonItem();
            this.menuAddBonusCard = new DevExpress.XtraBars.BarButtonItem();
            this.menuCheckPrice = new DevExpress.XtraBars.BarButtonItem();
            this.menuOpenInvoices = new DevExpress.XtraBars.BarButtonItem();
            this.menuShowCustomers = new DevExpress.XtraBars.BarButtonItem();
            this.menuSessionReport = new DevExpress.XtraBars.BarButtonItem();
            this.menuRecoverInvoices = new DevExpress.XtraBars.BarButtonItem();
            this.menuPrintLastInv = new DevExpress.XtraBars.BarButtonItem();
            this.menuOpenSettings = new DevExpress.XtraBars.BarButtonItem();
            this.menuExit = new DevExpress.XtraBars.BarButtonItem();
            this.skinRibbonGalleryBarItem1 = new DevExpress.XtraBars.SkinRibbonGalleryBarItem();
            this.menuCloseShift = new DevExpress.XtraBars.BarButtonItem();
            this.group = new DevExpress.XtraBars.Ribbon.RibbonPage();
            this.ribbonPageGroup1 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonPageGroup2 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonPageGroup3 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonPageGroup4 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.splitterMain = new DevExpress.XtraEditors.SplitContainerControl();
            this.ucTouchNumpad1 = new CashExpert.CommonUI.Controls.TouchControls.UcTouchNumpad();
            this.gc = new DevExpress.XtraGrid.GridControl();
            this.gv = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn5 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemPictureEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemPictureEdit();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn6 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn7 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn8 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn9 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.splitterRight = new DevExpress.XtraEditors.SplitContainerControl();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.separatorControl1 = new DevExpress.XtraEditors.SeparatorControl();
            this.lblInvoiceName = new DevExpress.XtraEditors.LabelControl();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.ucBonusInfo = new CashExpert.WindowsUI.Controls.UcBonusInfo();
            this.behaviorManager1 = new DevExpress.Utils.Behaviors.BehaviorManager(this.components);
            groupControl1 = new DevExpress.XtraEditors.GroupControl();
            groupControl2 = new DevExpress.XtraEditors.GroupControl();
            groupControl3 = new DevExpress.XtraEditors.GroupControl();
            panelControl1 = new DevExpress.XtraEditors.PanelControl();
            ((System.ComponentModel.ISupportInitialize)(groupControl1)).BeginInit();
            groupControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(groupControl2)).BeginInit();
            groupControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(groupControl3)).BeginInit();
            groupControl3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(panelControl1)).BeginInit();
            panelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitterMain)).BeginInit();
            this.splitterMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gc)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gv)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemPictureEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitterRight)).BeginInit();
            this.splitterRight.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.separatorControl1)).BeginInit();
            this.tableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.behaviorManager1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupControl1
            // 
            groupControl1.AppearanceCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            groupControl1.AppearanceCaption.Options.UseFont = true;
            groupControl1.AppearanceCaption.Options.UseTextOptions = true;
            groupControl1.AppearanceCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            groupControl1.Controls.Add(this.lblTotalAmountWithoutDiscunt);
            groupControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            groupControl1.Location = new System.Drawing.Point(3, 3);
            groupControl1.Name = "groupControl1";
            groupControl1.Size = new System.Drawing.Size(182, 91);
            groupControl1.TabIndex = 4;
            groupControl1.Text = "ზოგადი";
            // 
            // lblTotalAmountWithoutDiscunt
            // 
            this.lblTotalAmountWithoutDiscunt.Appearance.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalAmountWithoutDiscunt.Appearance.Options.UseFont = true;
            this.lblTotalAmountWithoutDiscunt.Appearance.Options.UseTextOptions = true;
            this.lblTotalAmountWithoutDiscunt.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblTotalAmountWithoutDiscunt.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblTotalAmountWithoutDiscunt.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblTotalAmountWithoutDiscunt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalAmountWithoutDiscunt.Location = new System.Drawing.Point(2, 25);
            this.lblTotalAmountWithoutDiscunt.Name = "lblTotalAmountWithoutDiscunt";
            this.lblTotalAmountWithoutDiscunt.Size = new System.Drawing.Size(178, 64);
            this.lblTotalAmountWithoutDiscunt.TabIndex = 2;
            this.lblTotalAmountWithoutDiscunt.Text = "00.00";
            // 
            // groupControl2
            // 
            groupControl2.AppearanceCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            groupControl2.AppearanceCaption.Options.UseFont = true;
            groupControl2.AppearanceCaption.Options.UseTextOptions = true;
            groupControl2.AppearanceCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            groupControl2.Controls.Add(this.lblDiscount);
            groupControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            groupControl2.Location = new System.Drawing.Point(191, 3);
            groupControl2.Name = "groupControl2";
            groupControl2.Size = new System.Drawing.Size(183, 91);
            groupControl2.TabIndex = 5;
            groupControl2.Text = "ფასდაკლება";
            // 
            // lblDiscount
            // 
            this.lblDiscount.Appearance.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiscount.Appearance.Options.UseFont = true;
            this.lblDiscount.Appearance.Options.UseTextOptions = true;
            this.lblDiscount.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblDiscount.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblDiscount.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblDiscount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDiscount.Location = new System.Drawing.Point(2, 25);
            this.lblDiscount.Name = "lblDiscount";
            this.lblDiscount.Size = new System.Drawing.Size(179, 64);
            this.lblDiscount.TabIndex = 2;
            this.lblDiscount.Text = "00.00, 0%";
            // 
            // groupControl3
            // 
            groupControl3.AppearanceCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            groupControl3.AppearanceCaption.Options.UseFont = true;
            groupControl3.AppearanceCaption.Options.UseTextOptions = true;
            groupControl3.AppearanceCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            groupControl3.Controls.Add(this.lblFinalAmount);
            groupControl3.Dock = System.Windows.Forms.DockStyle.Fill;
            groupControl3.Location = new System.Drawing.Point(3, 3);
            groupControl3.Name = "groupControl3";
            groupControl3.Padding = new System.Windows.Forms.Padding(2);
            groupControl3.Size = new System.Drawing.Size(371, 190);
            groupControl3.TabIndex = 6;
            groupControl3.Text = "შედეგი";
            // 
            // lblFinalAmount
            // 
            this.lblFinalAmount.Appearance.Font = new System.Drawing.Font("Impact", 72F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFinalAmount.Appearance.Options.UseFont = true;
            this.lblFinalAmount.Appearance.Options.UseTextOptions = true;
            this.lblFinalAmount.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblFinalAmount.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblFinalAmount.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblFinalAmount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFinalAmount.Location = new System.Drawing.Point(4, 27);
            this.lblFinalAmount.Name = "lblFinalAmount";
            this.lblFinalAmount.Size = new System.Drawing.Size(363, 159);
            this.lblFinalAmount.TabIndex = 2;
            this.lblFinalAmount.Text = "00.00";
            // 
            // panelControl1
            // 
            panelControl1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            panelControl1.Controls.Add(this.simpleButton1);
            panelControl1.Controls.Add(this.btnDown);
            panelControl1.Controls.Add(this.btnTop);
            panelControl1.Controls.Add(this.chkShowHideNumpad);
            panelControl1.Controls.Add(this.btnTrigSearch);
            panelControl1.Controls.Add(this.labelControl3);
            panelControl1.Controls.Add(this.labelControl2);
            panelControl1.Controls.Add(this.ucBarcodeControl1);
            panelControl1.Location = new System.Drawing.Point(12, 620);
            panelControl1.Name = "panelControl1";
            panelControl1.Size = new System.Drawing.Size(1149, 62);
            panelControl1.TabIndex = 8;
            // 
            // simpleButton1
            // 
            this.simpleButton1.AllowFocus = false;
            this.simpleButton1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton1.ImageOptions.Image")));
            this.simpleButton1.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.BottomCenter;
            this.simpleButton1.Location = new System.Drawing.Point(592, 10);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(77, 47);
            this.simpleButton1.TabIndex = 11;
            this.simpleButton1.Click += new System.EventHandler(this.PrintAndSave);
            // 
            // btnDown
            // 
            this.btnDown.AllowFocus = false;
            this.btnDown.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnDown.ImageOptions.Image")));
            this.btnDown.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.BottomCenter;
            this.btnDown.Location = new System.Drawing.Point(480, 10);
            this.btnDown.Name = "btnDown";
            this.btnDown.Size = new System.Drawing.Size(70, 47);
            this.btnDown.TabIndex = 10;
            this.btnDown.Click += new System.EventHandler(this.MoveFocusedRow);
            // 
            // btnTop
            // 
            this.btnTop.AllowFocus = false;
            this.btnTop.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnTop.ImageOptions.Image")));
            this.btnTop.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.BottomCenter;
            this.btnTop.Location = new System.Drawing.Point(404, 10);
            this.btnTop.Name = "btnTop";
            this.btnTop.Size = new System.Drawing.Size(70, 47);
            this.btnTop.TabIndex = 9;
            this.btnTop.Click += new System.EventHandler(this.MoveFocusedRow);
            // 
            // chkShowHideNumpad
            // 
            this.chkShowHideNumpad.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("chkShowHideNumpad.ImageOptions.Image")));
            this.chkShowHideNumpad.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.BottomCenter;
            this.chkShowHideNumpad.Location = new System.Drawing.Point(328, 10);
            this.chkShowHideNumpad.Name = "chkShowHideNumpad";
            this.chkShowHideNumpad.Size = new System.Drawing.Size(70, 47);
            this.chkShowHideNumpad.TabIndex = 8;
            this.chkShowHideNumpad.CheckedChanged += new System.EventHandler(this.ShowHideNumpad);
            // 
            // btnTrigSearch
            // 
            this.btnTrigSearch.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnTrigSearch.ImageOptions.Image")));
            this.btnTrigSearch.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.BottomCenter;
            this.btnTrigSearch.Location = new System.Drawing.Point(252, 10);
            this.btnTrigSearch.Name = "btnTrigSearch";
            this.btnTrigSearch.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.btnTrigSearch.Size = new System.Drawing.Size(70, 47);
            this.btnTrigSearch.TabIndex = 7;
            this.btnTrigSearch.Click += new System.EventHandler(this.TrigSearch);
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Options.UseTextOptions = true;
            this.labelControl3.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.labelControl3.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.labelControl3.Dock = System.Windows.Forms.DockStyle.Right;
            this.labelControl3.Location = new System.Drawing.Point(934, 2);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.labelControl3.Size = new System.Drawing.Size(213, 58);
            this.labelControl3.TabIndex = 0;
            this.labelControl3.Text = "Date time will be shown here";
            // 
            // labelControl2
            // 
            this.labelControl2.Location = new System.Drawing.Point(5, 27);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(54, 13);
            this.labelControl2.TabIndex = 6;
            this.labelControl2.Text = "ბარკოდი:";
            // 
            // ucBarcodeControl1
            // 
            this.ucBarcodeControl1.Location = new System.Drawing.Point(48, 7);
            this.ucBarcodeControl1.MaximumSize = new System.Drawing.Size(980, 129);
            this.ucBarcodeControl1.MinimumSize = new System.Drawing.Size(180, 29);
            this.ucBarcodeControl1.Name = "ucBarcodeControl1";
            this.ucBarcodeControl1.ShowSearchButton = false;
            this.ucBarcodeControl1.Size = new System.Drawing.Size(274, 53);
            this.ucBarcodeControl1.TabIndex = 5;
            this.ucBarcodeControl1.BarcodeScanned += new CashExpert.CommonUI.Controls.UcBarcodeControl.BarcodeScanHandler(this.ObjectScanned);
            // 
            // lblNotification
            // 
            this.lblNotification.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNotification.Appearance.Options.UseFont = true;
            this.lblNotification.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblNotification.Location = new System.Drawing.Point(12, 142);
            this.lblNotification.Name = "lblNotification";
            this.lblNotification.Size = new System.Drawing.Size(269, 20);
            this.lblNotification.TabIndex = 1;
            this.lblNotification.Text = "999 sayda sened gozlemededir";
            // 
            // lblUsername
            // 
            this.lblUsername.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUsername.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsername.Appearance.Options.UseFont = true;
            this.lblUsername.Appearance.Options.UseTextOptions = true;
            this.lblUsername.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lblUsername.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblUsername.Location = new System.Drawing.Point(781, 147);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(375, 14);
            this.lblUsername.TabIndex = 4;
            this.lblUsername.Text = "მოლარე: Filankəsov Bəhmənkəs";
            // 
            // ribbonControl1
            // 
            this.ribbonControl1.ApplicationCaption = "Tomas";
            this.ribbonControl1.ColorScheme = DevExpress.XtraBars.Ribbon.RibbonControlColorScheme.Orange;
            this.ribbonControl1.ExpandCollapseItem.Id = 0;
            this.ribbonControl1.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.ribbonControl1.ExpandCollapseItem,
            this.menuNewSelling,
            this.menuNewReturn,
            this.menuAddProduct,
            this.menuFastSelection,
            this.menuRemoveRow,
            this.menuGiftRow,
            this.menuChangeQuantity,
            this.menuChangePrice,
            this.menuSuspendInvoice,
            this.menuShowSuspendedInvoices,
            this.menuCancelDocument,
            this.menuCalculateRemainder,
            this.menuAddManualDiscount,
            this.menuAddBonusCard,
            this.menuCheckPrice,
            this.menuOpenInvoices,
            this.menuShowCustomers,
            this.menuSessionReport,
            this.menuRecoverInvoices,
            this.menuPrintLastInv,
            this.menuOpenSettings,
            this.menuExit,
            this.skinRibbonGalleryBarItem1,
            this.menuCloseShift});
            this.ribbonControl1.Location = new System.Drawing.Point(0, 0);
            this.ribbonControl1.MaxItemId = 30;
            this.ribbonControl1.Name = "ribbonControl1";
            this.ribbonControl1.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] {
            this.group});
            this.ribbonControl1.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False;
            this.ribbonControl1.ShowDisplayOptionsMenuButton = DevExpress.Utils.DefaultBoolean.False;
            this.ribbonControl1.ShowExpandCollapseButton = DevExpress.Utils.DefaultBoolean.False;
            this.ribbonControl1.ShowPageHeadersInFormCaption = DevExpress.Utils.DefaultBoolean.False;
            this.ribbonControl1.ShowPageHeadersMode = DevExpress.XtraBars.Ribbon.ShowPageHeadersMode.Hide;
            this.ribbonControl1.ShowQatLocationSelector = false;
            this.ribbonControl1.ShowToolbarCustomizeItem = false;
            this.ribbonControl1.Size = new System.Drawing.Size(1173, 95);
            this.ribbonControl1.Toolbar.ShowCustomizeItem = false;
            this.ribbonControl1.ToolbarLocation = DevExpress.XtraBars.Ribbon.RibbonQuickAccessToolbarLocation.Hidden;
            this.ribbonControl1.Click += new System.EventHandler(this.ribbonControl1_Click);
            // 
            // menuNewSelling
            // 
            this.menuNewSelling.Caption = "ახალი გაყიდვა";
            this.menuNewSelling.Id = 1;
            this.menuNewSelling.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("menuNewSelling.ImageOptions.Image")));
            this.menuNewSelling.ItemShortcut = new DevExpress.XtraBars.BarShortcut(System.Windows.Forms.Keys.F12);
            this.menuNewSelling.Name = "menuNewSelling";
            this.menuNewSelling.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.menuNewSelling.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.CreateInvoiceMenuItemsClick);
            // 
            // menuNewReturn
            // 
            this.menuNewReturn.Caption = "ახალი დაბრუნება";
            this.menuNewReturn.Id = 2;
            this.menuNewReturn.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("menuNewReturn.ImageOptions.Image")));
            this.menuNewReturn.ItemShortcut = new DevExpress.XtraBars.BarShortcut((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.F12));
            this.menuNewReturn.Name = "menuNewReturn";
            this.menuNewReturn.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.menuNewReturn.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.CreateInvoiceMenuItemsClick);
            // 
            // menuAddProduct
            // 
            this.menuAddProduct.Caption = "პროდუქტის არჩევა";
            this.menuAddProduct.Id = 3;
            this.menuAddProduct.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("menuAddProduct.ImageOptions.Image")));
            this.menuAddProduct.ItemShortcut = new DevExpress.XtraBars.BarShortcut(System.Windows.Forms.Keys.F1);
            this.menuAddProduct.Name = "menuAddProduct";
            this.menuAddProduct.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.menuAddProduct.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.InvoiceMenuItemsClick);
            // 
            // menuFastSelection
            // 
            this.menuFastSelection.Caption = "სწრაფი არჩევანი";
            this.menuFastSelection.Id = 4;
            this.menuFastSelection.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("menuFastSelection.ImageOptions.Image")));
            this.menuFastSelection.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("menuFastSelection.ImageOptions.LargeImage")));
            this.menuFastSelection.ItemShortcut = new DevExpress.XtraBars.BarShortcut(System.Windows.Forms.Keys.F2);
            this.menuFastSelection.Name = "menuFastSelection";
            this.menuFastSelection.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.menuFastSelection.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.InvoiceMenuItemsClick);
            // 
            // menuRemoveRow
            // 
            this.menuRemoveRow.Caption = "ხაზის წაშლა";
            this.menuRemoveRow.Id = 5;
            this.menuRemoveRow.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("menuRemoveRow.ImageOptions.Image")));
            this.menuRemoveRow.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("menuRemoveRow.ImageOptions.LargeImage")));
            this.menuRemoveRow.ItemShortcut = new DevExpress.XtraBars.BarShortcut(System.Windows.Forms.Keys.Delete);
            this.menuRemoveRow.Name = "menuRemoveRow";
            this.menuRemoveRow.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.SmallWithText;
            this.menuRemoveRow.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.RowMenuItemsClick);
            // 
            // menuGiftRow
            // 
            this.menuGiftRow.Caption = "აჩუქე";
            this.menuGiftRow.Id = 6;
            this.menuGiftRow.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("menuGiftRow.ImageOptions.Image")));
            this.menuGiftRow.ItemShortcut = new DevExpress.XtraBars.BarShortcut((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.G));
            this.menuGiftRow.Name = "menuGiftRow";
            this.menuGiftRow.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.RowMenuItemsClick);
            // 
            // menuChangeQuantity
            // 
            this.menuChangeQuantity.Caption = "რაოდენობის შეცვლა";
            this.menuChangeQuantity.Id = 7;
            this.menuChangeQuantity.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("menuChangeQuantity.ImageOptions.Image")));
            this.menuChangeQuantity.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("menuChangeQuantity.ImageOptions.LargeImage")));
            this.menuChangeQuantity.ItemShortcut = new DevExpress.XtraBars.BarShortcut(System.Windows.Forms.Keys.F8);
            this.menuChangeQuantity.Name = "menuChangeQuantity";
            this.menuChangeQuantity.RibbonStyle = ((DevExpress.XtraBars.Ribbon.RibbonItemStyles)(((DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large | DevExpress.XtraBars.Ribbon.RibbonItemStyles.SmallWithText) 
            | DevExpress.XtraBars.Ribbon.RibbonItemStyles.SmallWithoutText)));
            this.menuChangeQuantity.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.RowMenuItemsClick);
            // 
            // menuChangePrice
            // 
            this.menuChangePrice.Caption = "ფასის შეცვლა";
            this.menuChangePrice.Id = 8;
            this.menuChangePrice.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("menuChangePrice.ImageOptions.Image")));
            this.menuChangePrice.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("menuChangePrice.ImageOptions.LargeImage")));
            this.menuChangePrice.ItemShortcut = new DevExpress.XtraBars.BarShortcut((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.P));
            this.menuChangePrice.Name = "menuChangePrice";
            this.menuChangePrice.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.SmallWithText;
            this.menuChangePrice.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.RowMenuItemsClick);
            // 
            // menuSuspendInvoice
            // 
            this.menuSuspendInvoice.Caption = "დაალოდინე";
            this.menuSuspendInvoice.Id = 10;
            this.menuSuspendInvoice.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("menuSuspendInvoice.ImageOptions.Image")));
            this.menuSuspendInvoice.ItemShortcut = new DevExpress.XtraBars.BarShortcut(System.Windows.Forms.Keys.F3);
            this.menuSuspendInvoice.Name = "menuSuspendInvoice";
            this.menuSuspendInvoice.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.menuSuspendInvoice.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.InvoiceMenuItemsClick);
            // 
            // menuShowSuspendedInvoices
            // 
            this.menuShowSuspendedInvoices.Caption = "საბუთის აღდგენა";
            this.menuShowSuspendedInvoices.Id = 11;
            this.menuShowSuspendedInvoices.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("menuShowSuspendedInvoices.ImageOptions.Image")));
            this.menuShowSuspendedInvoices.ItemShortcut = new DevExpress.XtraBars.BarShortcut(System.Windows.Forms.Keys.F4);
            this.menuShowSuspendedInvoices.Name = "menuShowSuspendedInvoices";
            this.menuShowSuspendedInvoices.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.menuShowSuspendedInvoices.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.InvoiceMenuItemsClick);
            // 
            // menuCancelDocument
            // 
            this.menuCancelDocument.Caption = "საბუთის გაუქმება";
            this.menuCancelDocument.Id = 12;
            this.menuCancelDocument.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("menuCancelDocument.ImageOptions.Image")));
            this.menuCancelDocument.ItemShortcut = new DevExpress.XtraBars.BarShortcut(System.Windows.Forms.Keys.F7);
            this.menuCancelDocument.Name = "menuCancelDocument";
            this.menuCancelDocument.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.menuCancelDocument.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.InvoiceMenuItemsClick);
            // 
            // menuCalculateRemainder
            // 
            this.menuCalculateRemainder.Caption = "ნარჩენის გამოანგარიშება";
            this.menuCalculateRemainder.Id = 13;
            this.menuCalculateRemainder.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("menuCalculateRemainder.ImageOptions.Image")));
            this.menuCalculateRemainder.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("menuCalculateRemainder.ImageOptions.LargeImage")));
            this.menuCalculateRemainder.ItemShortcut = new DevExpress.XtraBars.BarShortcut(System.Windows.Forms.Keys.F10);
            this.menuCalculateRemainder.Name = "menuCalculateRemainder";
            this.menuCalculateRemainder.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.SmallWithText;
            this.menuCalculateRemainder.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.InvoiceMenuItemsClick);
            // 
            // menuAddManualDiscount
            // 
            this.menuAddManualDiscount.Caption = "ფასდაკლების დამატება";
            this.menuAddManualDiscount.Id = 14;
            this.menuAddManualDiscount.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("menuAddManualDiscount.ImageOptions.Image")));
            this.menuAddManualDiscount.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("menuAddManualDiscount.ImageOptions.LargeImage")));
            this.menuAddManualDiscount.ItemShortcut = new DevExpress.XtraBars.BarShortcut((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D));
            this.menuAddManualDiscount.Name = "menuAddManualDiscount";
            this.menuAddManualDiscount.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.SmallWithText;
            this.menuAddManualDiscount.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.InvoiceMenuItemsClick);
            // 
            // menuAddBonusCard
            // 
            this.menuAddBonusCard.Caption = "ბონუსის ბარათი";
            this.menuAddBonusCard.Id = 15;
            this.menuAddBonusCard.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("menuAddBonusCard.ImageOptions.Image")));
            this.menuAddBonusCard.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("menuAddBonusCard.ImageOptions.LargeImage")));
            this.menuAddBonusCard.ItemShortcut = new DevExpress.XtraBars.BarShortcut(System.Windows.Forms.Keys.F11);
            this.menuAddBonusCard.Name = "menuAddBonusCard";
            this.menuAddBonusCard.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.InvoiceMenuItemsClick);
            // 
            // menuCheckPrice
            // 
            this.menuCheckPrice.Caption = "ფასის შემოწმება";
            this.menuCheckPrice.Id = 16;
            this.menuCheckPrice.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("menuCheckPrice.ImageOptions.Image")));
            this.menuCheckPrice.ItemShortcut = new DevExpress.XtraBars.BarShortcut(System.Windows.Forms.Keys.F5);
            this.menuCheckPrice.Name = "menuCheckPrice";
            this.menuCheckPrice.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.menuCheckPrice.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.UserMenuItemsClick);
            // 
            // menuOpenInvoices
            // 
            this.menuOpenInvoices.Caption = "საბუთები";
            this.menuOpenInvoices.Id = 17;
            this.menuOpenInvoices.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("menuOpenInvoices.ImageOptions.Image")));
            this.menuOpenInvoices.ItemShortcut = new DevExpress.XtraBars.BarShortcut(System.Windows.Forms.Keys.F9);
            this.menuOpenInvoices.Name = "menuOpenInvoices";
            this.menuOpenInvoices.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.menuOpenInvoices.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.UserMenuItemsClick);
            // 
            // menuShowCustomers
            // 
            this.menuShowCustomers.Caption = "კლიენტების სია";
            this.menuShowCustomers.Id = 18;
            this.menuShowCustomers.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("menuShowCustomers.ImageOptions.Image")));
            this.menuShowCustomers.ItemShortcut = new DevExpress.XtraBars.BarShortcut((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.F11));
            this.menuShowCustomers.Name = "menuShowCustomers";
            this.menuShowCustomers.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.menuShowCustomers.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.UserMenuItemsClick);
            // 
            // menuSessionReport
            // 
            this.menuSessionReport.Caption = "სმენის აღრიცხვა";
            this.menuSessionReport.Id = 19;
            this.menuSessionReport.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("menuSessionReport.ImageOptions.Image")));
            this.menuSessionReport.ItemShortcut = new DevExpress.XtraBars.BarShortcut(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                | System.Windows.Forms.Keys.H));
            this.menuSessionReport.Name = "menuSessionReport";
            this.menuSessionReport.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.menuSessionReport.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.UserMenuItemsClick);
            // 
            // menuRecoverInvoices
            // 
            this.menuRecoverInvoices.Caption = "საბუთის აღდგენა";
            this.menuRecoverInvoices.Id = 20;
            this.menuRecoverInvoices.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("menuRecoverInvoices.ImageOptions.Image")));
            this.menuRecoverInvoices.Name = "menuRecoverInvoices";
            this.menuRecoverInvoices.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.menuRecoverInvoices.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.UserMenuItemsClick);
            // 
            // menuPrintLastInv
            // 
            this.menuPrintLastInv.Caption = "ხელახლა დაბეჭდვა";
            this.menuPrintLastInv.Id = 22;
            this.menuPrintLastInv.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("menuPrintLastInv.ImageOptions.Image")));
            this.menuPrintLastInv.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("menuPrintLastInv.ImageOptions.LargeImage")));
            this.menuPrintLastInv.ItemShortcut = new DevExpress.XtraBars.BarShortcut(System.Windows.Forms.Keys.F6);
            this.menuPrintLastInv.Name = "menuPrintLastInv";
            this.menuPrintLastInv.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.SmallWithText;
            this.menuPrintLastInv.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.UserMenuItemsClick);
            // 
            // menuOpenSettings
            // 
            this.menuOpenSettings.Caption = "პარამეტრები";
            this.menuOpenSettings.Id = 23;
            this.menuOpenSettings.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("menuOpenSettings.ImageOptions.Image")));
            this.menuOpenSettings.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("menuOpenSettings.ImageOptions.LargeImage")));
            this.menuOpenSettings.Name = "menuOpenSettings";
            this.menuOpenSettings.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.SmallWithText;
            this.menuOpenSettings.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.UserMenuItemsClick);
            // 
            // menuExit
            // 
            this.menuExit.Caption = "პროგრამიდან გამოსვლა";
            this.menuExit.Id = 24;
            this.menuExit.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("menuExit.ImageOptions.Image")));
            this.menuExit.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("menuExit.ImageOptions.LargeImage")));
            this.menuExit.ItemShortcut = new DevExpress.XtraBars.BarShortcut((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.F4));
            this.menuExit.Name = "menuExit";
            this.menuExit.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.SmallWithText;
            this.menuExit.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.UserMenuItemsClick);
            // 
            // skinRibbonGalleryBarItem1
            // 
            this.skinRibbonGalleryBarItem1.Caption = "თემა";
            this.skinRibbonGalleryBarItem1.Id = 25;
            this.skinRibbonGalleryBarItem1.Name = "skinRibbonGalleryBarItem1";
            this.skinRibbonGalleryBarItem1.GalleryItemClick += new DevExpress.XtraBars.Ribbon.GalleryItemClickEventHandler(this.ChangeSkin);
            // 
            // menuCloseShift
            // 
            this.menuCloseShift.Caption = "Növbəni bağla";
            this.menuCloseShift.Id = 29;
            this.menuCloseShift.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("menuCloseShift.ImageOptions.Image")));
            this.menuCloseShift.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("menuCloseShift.ImageOptions.LargeImage")));
            this.menuCloseShift.Name = "menuCloseShift";
            this.menuCloseShift.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.CreateInvoiceMenuItemsClick);
            // 
            // group
            // 
            this.group.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] {
            this.ribbonPageGroup1,
            this.ribbonPageGroup2,
            this.ribbonPageGroup3,
            this.ribbonPageGroup4});
            this.group.Name = "group";
            this.group.Text = "ოპერაციები";
            // 
            // ribbonPageGroup1
            // 
            this.ribbonPageGroup1.ItemLinks.Add(this.menuNewSelling);
            this.ribbonPageGroup1.ItemLinks.Add(this.menuNewReturn);
            this.ribbonPageGroup1.ItemLinks.Add(this.menuCloseShift);
            this.ribbonPageGroup1.Name = "ribbonPageGroup1";
            this.ribbonPageGroup1.Text = "ახალი საბუთი";
            // 
            // ribbonPageGroup2
            // 
            this.ribbonPageGroup2.ItemLinks.Add(this.menuChangeQuantity);
            this.ribbonPageGroup2.ItemLinks.Add(this.menuGiftRow);
            this.ribbonPageGroup2.ItemLinks.Add(this.menuRemoveRow);
            this.ribbonPageGroup2.ItemLinks.Add(this.menuChangePrice);
            this.ribbonPageGroup2.Name = "ribbonPageGroup2";
            this.ribbonPageGroup2.Text = "ხაზის ოპერაციები";
            // 
            // ribbonPageGroup3
            // 
            this.ribbonPageGroup3.ItemLinks.Add(this.menuAddProduct);
            this.ribbonPageGroup3.ItemLinks.Add(this.menuFastSelection);
            this.ribbonPageGroup3.ItemLinks.Add(this.menuSuspendInvoice);
            this.ribbonPageGroup3.ItemLinks.Add(this.menuShowSuspendedInvoices);
            this.ribbonPageGroup3.ItemLinks.Add(this.menuCancelDocument);
            this.ribbonPageGroup3.ItemLinks.Add(this.menuCalculateRemainder);
            this.ribbonPageGroup3.ItemLinks.Add(this.menuAddManualDiscount);
            this.ribbonPageGroup3.ItemLinks.Add(this.menuAddBonusCard);
            this.ribbonPageGroup3.Name = "ribbonPageGroup3";
            this.ribbonPageGroup3.Text = "საბუთების ოპერაცია";
            // 
            // ribbonPageGroup4
            // 
            this.ribbonPageGroup4.ItemLinks.Add(this.skinRibbonGalleryBarItem1);
            this.ribbonPageGroup4.ItemLinks.Add(this.menuCheckPrice);
            this.ribbonPageGroup4.ItemLinks.Add(this.menuOpenInvoices);
            this.ribbonPageGroup4.ItemLinks.Add(this.menuShowCustomers);
            this.ribbonPageGroup4.ItemLinks.Add(this.menuSessionReport);
            this.ribbonPageGroup4.ItemLinks.Add(this.menuRecoverInvoices);
            this.ribbonPageGroup4.ItemLinks.Add(this.menuPrintLastInv);
            this.ribbonPageGroup4.ItemLinks.Add(this.menuOpenSettings);
            this.ribbonPageGroup4.ItemLinks.Add(this.menuExit);
            this.ribbonPageGroup4.Name = "ribbonPageGroup4";
            this.ribbonPageGroup4.Text = "მოლარეს ოპერაციები";
            // 
            // splitterMain
            // 
            this.splitterMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitterMain.FixedPanel = DevExpress.XtraEditors.SplitFixedPanel.Panel2;
            this.splitterMain.Location = new System.Drawing.Point(12, 168);
            this.splitterMain.Name = "splitterMain";
            this.splitterMain.Panel1.Controls.Add(this.ucTouchNumpad1);
            this.splitterMain.Panel1.Controls.Add(this.gc);
            this.splitterMain.Panel1.Text = "Panel1";
            this.splitterMain.Panel2.Controls.Add(this.splitterRight);
            this.splitterMain.Panel2.Text = "Panel2";
            this.splitterMain.Size = new System.Drawing.Size(1149, 446);
            this.splitterMain.SplitterPosition = 377;
            this.splitterMain.TabIndex = 1;
            this.splitterMain.Text = "splitContainerControl1";
            // 
            // ucTouchNumpad1
            // 
            this.ucTouchNumpad1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.ucTouchNumpad1.Location = new System.Drawing.Point(328, 161);
            this.ucTouchNumpad1.Margin = new System.Windows.Forms.Padding(0);
            this.ucTouchNumpad1.Name = "ucTouchNumpad1";
            this.ucTouchNumpad1.Size = new System.Drawing.Size(230, 275);
            this.ucTouchNumpad1.TabIndex = 1;
            this.ucTouchNumpad1.Visible = false;
            // 
            // gc
            // 
            this.gc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gc.Location = new System.Drawing.Point(0, 0);
            this.gc.MainView = this.gv;
            this.gc.MenuManager = this.ribbonControl1;
            this.gc.Name = "gc";
            this.gc.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemPictureEdit1});
            this.gc.Size = new System.Drawing.Size(767, 446);
            this.gc.TabIndex = 0;
            this.gc.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gv});
            // 
            // gv
            // 
            this.gv.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn5,
            this.gridColumn1,
            this.gridColumn2,
            this.gridColumn3,
            this.gridColumn4,
            this.gridColumn6,
            this.gridColumn7,
            this.gridColumn8,
            this.gridColumn9});
            this.gv.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.None;
            this.gv.GridControl = this.gc;
            this.gv.Name = "gv";
            this.gv.OptionsBehavior.Editable = false;
            this.gv.OptionsFilter.AllowColumnMRUFilterList = false;
            this.gv.OptionsFilter.AllowFilterEditor = false;
            this.gv.OptionsFilter.ColumnFilterPopupMode = DevExpress.XtraGrid.Columns.ColumnFilterPopupMode.Classic;
            this.gv.OptionsFind.FindNullPrompt = "Axtarış...";
            this.gv.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gv.OptionsView.ShowDetailButtons = false;
            this.gv.OptionsView.ShowGroupPanel = false;
            // 
            // gridColumn5
            // 
            this.gridColumn5.Caption = " ";
            this.gridColumn5.ColumnEdit = this.repositoryItemPictureEdit1;
            this.gridColumn5.FieldName = "StateIndicator";
            this.gridColumn5.MaxWidth = 25;
            this.gridColumn5.MinWidth = 25;
            this.gridColumn5.Name = "gridColumn5";
            this.gridColumn5.Visible = true;
            this.gridColumn5.VisibleIndex = 0;
            this.gridColumn5.Width = 25;
            // 
            // repositoryItemPictureEdit1
            // 
            this.repositoryItemPictureEdit1.Name = "repositoryItemPictureEdit1";
            this.repositoryItemPictureEdit1.NullText = " ";
            // 
            // gridColumn1
            // 
            this.gridColumn1.Caption = "პროდუქტის დასახელება";
            this.gridColumn1.FieldName = "Detail.Product.Name";
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 1;
            this.gridColumn1.Width = 143;
            // 
            // gridColumn2
            // 
            this.gridColumn2.Caption = "ფასი";
            this.gridColumn2.DisplayFormat.FormatString = "N2";
            this.gridColumn2.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gridColumn2.FieldName = "Detail.SoldPrice";
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 5;
            this.gridColumn2.Width = 82;
            // 
            // gridColumn3
            // 
            this.gridColumn3.Caption = "რაოდენობა";
            this.gridColumn3.DisplayFormat.FormatString = "N3";
            this.gridColumn3.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gridColumn3.FieldName = "Detail.Quantity";
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.Visible = true;
            this.gridColumn3.VisibleIndex = 6;
            this.gridColumn3.Width = 68;
            // 
            // gridColumn4
            // 
            this.gridColumn4.Caption = "თანხა";
            this.gridColumn4.DisplayFormat.FormatString = "N2";
            this.gridColumn4.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gridColumn4.FieldName = "Detail.Amount";
            this.gridColumn4.Name = "gridColumn4";
            this.gridColumn4.Visible = true;
            this.gridColumn4.VisibleIndex = 8;
            this.gridColumn4.Width = 87;
            // 
            // gridColumn6
            // 
            this.gridColumn6.Caption = "ორგინარული ფასი";
            this.gridColumn6.DisplayFormat.FormatString = "N2";
            this.gridColumn6.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gridColumn6.FieldName = "Detail.Product.Price";
            this.gridColumn6.Name = "gridColumn6";
            this.gridColumn6.Visible = true;
            this.gridColumn6.VisibleIndex = 3;
            this.gridColumn6.Width = 86;
            // 
            // gridColumn7
            // 
            this.gridColumn7.Caption = "ფასდაკლების პროცენტი";
            this.gridColumn7.FieldName = "Detail.TotalDiscountPercent";
            this.gridColumn7.Name = "gridColumn7";
            this.gridColumn7.Visible = true;
            this.gridColumn7.VisibleIndex = 4;
            this.gridColumn7.Width = 94;
            // 
            // gridColumn8
            // 
            this.gridColumn8.Caption = "ფასდაკლების გარეშე";
            this.gridColumn8.FieldName = "Detail.OriginalAmount";
            this.gridColumn8.Name = "gridColumn8";
            this.gridColumn8.Visible = true;
            this.gridColumn8.VisibleIndex = 7;
            this.gridColumn8.Width = 78;
            // 
            // gridColumn9
            // 
            this.gridColumn9.Caption = "ბარკოდი";
            this.gridColumn9.FieldName = "Detail.Product.Barcode";
            this.gridColumn9.Name = "gridColumn9";
            this.gridColumn9.Visible = true;
            this.gridColumn9.VisibleIndex = 2;
            this.gridColumn9.Width = 112;
            // 
            // splitterRight
            // 
            this.splitterRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitterRight.Horizontal = false;
            this.splitterRight.Location = new System.Drawing.Point(0, 0);
            this.splitterRight.Name = "splitterRight";
            this.splitterRight.Panel1.Controls.Add(this.tableLayoutPanel2);
            this.splitterRight.Panel1.Controls.Add(this.tableLayoutPanel1);
            this.splitterRight.Panel1.Controls.Add(this.separatorControl1);
            this.splitterRight.Panel1.Controls.Add(this.lblInvoiceName);
            this.splitterRight.Panel1.Text = "Panel1";
            this.splitterRight.Panel2.Controls.Add(this.tableLayoutPanel3);
            this.splitterRight.Panel2.Text = "Panel2";
            this.splitterRight.Size = new System.Drawing.Size(377, 446);
            this.splitterRight.SplitterPosition = 357;
            this.splitterRight.TabIndex = 0;
            this.splitterRight.Text = "splitContainerControl2";
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.Controls.Add(groupControl3, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 161);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 196F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(377, 196);
            this.tableLayoutPanel2.TabIndex = 8;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(groupControl2, 1, 0);
            this.tableLayoutPanel1.Controls.Add(groupControl1, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 64);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 97F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(377, 97);
            this.tableLayoutPanel1.TabIndex = 7;
            // 
            // separatorControl1
            // 
            this.separatorControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.separatorControl1.Location = new System.Drawing.Point(0, 43);
            this.separatorControl1.Name = "separatorControl1";
            this.separatorControl1.Size = new System.Drawing.Size(377, 21);
            this.separatorControl1.TabIndex = 5;
            // 
            // lblInvoiceName
            // 
            this.lblInvoiceName.Appearance.Font = new System.Drawing.Font("Tahoma", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInvoiceName.Appearance.Options.UseFont = true;
            this.lblInvoiceName.Appearance.Options.UseTextOptions = true;
            this.lblInvoiceName.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblInvoiceName.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblInvoiceName.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblInvoiceName.Location = new System.Drawing.Point(0, 0);
            this.lblInvoiceName.Name = "lblInvoiceName";
            this.lblInvoiceName.Size = new System.Drawing.Size(377, 43);
            this.lblInvoiceName.TabIndex = 5;
            this.lblInvoiceName.Text = "SATIŞ";
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 1;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel3.Controls.Add(this.ucBonusInfo, 0, 0);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 1;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 84F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(377, 84);
            this.tableLayoutPanel3.TabIndex = 0;
            // 
            // ucBonusInfo
            // 
            this.ucBonusInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucBonusInfo.Location = new System.Drawing.Point(3, 3);
            this.ucBonusInfo.Name = "ucBonusInfo";
            this.ucBonusInfo.Size = new System.Drawing.Size(371, 78);
            this.ucBonusInfo.TabIndex = 0;
            // 
            // FormCrudInvoiceTouch
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1173, 688);
            this.CloseWithEsc = false;
            this.Controls.Add(this.lblNotification);
            this.Controls.Add(panelControl1);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.ribbonControl1);
            this.Controls.Add(this.splitterMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormCrudInvoiceTouch";
            this.Text = "Cash Expert";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FormIsClosed);
            this.Load += new System.EventHandler(this.FormLoaded);
            ((System.ComponentModel.ISupportInitialize)(groupControl1)).EndInit();
            groupControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(groupControl2)).EndInit();
            groupControl2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(groupControl3)).EndInit();
            groupControl3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(panelControl1)).EndInit();
            panelControl1.ResumeLayout(false);
            panelControl1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitterMain)).EndInit();
            this.splitterMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gc)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gv)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemPictureEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitterRight)).EndInit();
            this.splitterRight.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.separatorControl1)).EndInit();
            this.tableLayoutPanel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.behaviorManager1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl1;
        private DevExpress.XtraBars.Ribbon.RibbonPage group;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup1;
        private DevExpress.XtraBars.BarButtonItem menuNewSelling;
        private DevExpress.XtraBars.BarButtonItem menuNewReturn;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup2;
        private DevExpress.XtraBars.BarButtonItem menuAddProduct;
        private DevExpress.XtraBars.BarButtonItem menuFastSelection;
        private DevExpress.XtraBars.BarButtonItem menuRemoveRow;
        private DevExpress.XtraBars.BarButtonItem menuGiftRow;
        private DevExpress.XtraBars.BarButtonItem menuChangeQuantity;
        private DevExpress.XtraBars.BarButtonItem menuChangePrice;
        private DevExpress.XtraBars.BarButtonItem menuSuspendInvoice;
        private DevExpress.XtraBars.BarButtonItem menuShowSuspendedInvoices;
        private DevExpress.XtraBars.BarButtonItem menuCancelDocument;
        private DevExpress.XtraBars.BarButtonItem menuCalculateRemainder;
        private DevExpress.XtraBars.BarButtonItem menuAddManualDiscount;
        private DevExpress.XtraBars.BarButtonItem menuAddBonusCard;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup3;
        private DevExpress.XtraEditors.SplitContainerControl splitterMain;
        private DevExpress.XtraGrid.GridControl gc;
        private DevExpress.XtraGrid.Views.Grid.GridView gv;
        private DevExpress.XtraEditors.SplitContainerControl splitterRight;
        private DevExpress.XtraEditors.LabelControl lblDiscount;
        private DevExpress.XtraEditors.LabelControl lblTotalAmountWithoutDiscunt;
        private DevExpress.XtraEditors.LabelControl lblFinalAmount;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private DevExpress.XtraEditors.LabelControl lblUsername;
        private DevExpress.XtraEditors.LabelControl lblInvoiceName;
        private DevExpress.XtraEditors.SeparatorControl separatorControl1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn5;
        private DevExpress.XtraEditors.Repository.RepositoryItemPictureEdit repositoryItemPictureEdit1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn6;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn7;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private Controls.UcBonusInfo ucBonusInfo;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup4;
        private DevExpress.XtraBars.BarButtonItem menuCheckPrice;
        private DevExpress.XtraBars.BarButtonItem menuOpenInvoices;
        private DevExpress.XtraBars.BarButtonItem menuShowCustomers;
        private DevExpress.XtraBars.BarButtonItem menuSessionReport;
        private DevExpress.XtraBars.BarButtonItem menuRecoverInvoices;
        private DevExpress.XtraBars.BarButtonItem menuPrintLastInv;
        private DevExpress.XtraBars.BarButtonItem menuOpenSettings;
        private DevExpress.XtraBars.BarButtonItem menuExit;
        private DevExpress.XtraBars.SkinRibbonGalleryBarItem skinRibbonGalleryBarItem1;
        private CommonUI.Controls.UcBarcodeControl ucBarcodeControl1;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.Utils.Behaviors.BehaviorManager behaviorManager1;
        private DevExpress.XtraEditors.LabelControl lblNotification;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn8;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn9;
        private DevExpress.XtraEditors.SimpleButton btnTrigSearch;
        private DevExpress.XtraEditors.CheckButton chkShowHideNumpad;
        private DevExpress.XtraEditors.SimpleButton btnDown;
        private DevExpress.XtraEditors.SimpleButton btnTop;
        private CommonUI.Controls.TouchControls.UcTouchNumpad ucTouchNumpad1;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        private DevExpress.XtraBars.BarButtonItem menuCloseShift;
    }
}