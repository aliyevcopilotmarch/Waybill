using CashExpert.CommonUI.Controllers;
using CashExpert.CommonUI.Views;
using CashExpert.CommonUI.Views.Abstract;
using CashExpert.Core;
using CashExpert.Core.Domain.Entities;
using CashExpert.Core.Infrastructure;
using CashExpert.Core.Log;
using CashExpert.Core.Services;
using CashExpert.WindowsUI.Configuration;
using CashExpert.WindowsUI.Controllers;
using CashExpert.WindowsUI.Forms;
using CashExpert.WindowsUI.HelpersAndExtensions;
using CashExpert.WindowsUI.Views;
using CashExpert.WindowsUI.Views.Abstract;
using DevExpress.Localizations;
using DevExpress.LookAndFeel;
using DevExpress.XtraBars.Localization;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Localization;
using DevExpress.XtraPrinting.Localization;
using System;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Windows.Forms;
using TxLicenseManager;

namespace CashExpert.WindowsUI
{
    static class Program
    {
        [System.Runtime.InteropServices.DllImport("gdi32.dll")]
        private static extern IntPtr AddFontMemResourceEx(IntPtr pbFont, uint cbFont, IntPtr pdv, [System.Runtime.InteropServices.In] ref uint pcFonts);

        private static PrivateFontCollection fonts = null;

        [STAThread]
        static void Main()
        {
            
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            //GridLocalizer.Active = new AzeriGirdLocalizer();
            //Localizer.Active = new AzeriDevExpressLocalizer();
            //PreviewLocalizer.Active = new AzeriPreviewLocalizer();
            //BarLocalizer.Active = new AzeriRibbonLocalizer();


            GridLocalizer.Active = new GeorgiaGirdLocalizer();
            Localizer.Active = new GeorgiaDevExpressLocalizer();
            PreviewLocalizer.Active = new GeorgiaPreviewLocalizer();
            BarLocalizer.Active = new GeorgiaRibbonLocalizer();

            DevExpress.UserSkins.BonusSkins.Register();
            WindowsFormsSettings.ColumnFilterPopupMode = ColumnFilterPopupMode.Classic;

            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("az");
            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo("az");
            System.Threading.Thread.CurrentThread.CurrentUICulture.NumberFormat.NumberDecimalSeparator = ".";
            System.Threading.Thread.CurrentThread.CurrentCulture.NumberFormat.NumberDecimalSeparator = ".";

            System.Threading.Thread.CurrentThread.CurrentUICulture.NumberFormat.NumberGroupSeparator = "";
            System.Threading.Thread.CurrentThread.CurrentCulture.NumberFormat.NumberGroupSeparator = "";
            //Application.Run(new Form1());

            LicenseManager mgr = new LicenseManager(InternalSoftwareName);
            if (!mgr.IsRegistered())
                using (FormRegistration frm = new FormRegistration())
                    frm.ShowDialog();
                          
            if (!mgr.IsRegistered()) return;

            using (FormStartScreem frm = new FormStartScreem())
            {
                var rs = frm.ShowDialog();
                if (rs != DialogResult.OK)
                    return;
            }
            
            AddBindings();

            var cc = new AuthenticationController((IUserAuthenticationView)Kernel.DependencyResolver.GetObject(typeof(IUserAuthenticationView)));
            var user = cc.GetUser(GeneralSettings.Get().AuthenticationMode);
            if (user == null) { Application.Exit(); return; }
            CurrentUser = user;


            var x = UserLookAndFeel.Default;
            x.SkinName = UISettings.Get().Theme;

            InvoiceSerializer = new JsonInvoiceSerializer();
            ExpertLogger.ManageLogFileAsync(LogConfig.GetConfig());
            LogHelper.WriteLog(LogTypes.Info, $"{CurrentUser.Fullname} adlı istifadəçi proqrama giriş etdi");



            new InvoiceController((IInvoiceView)Kernel.DependencyResolver.GetObject(typeof(IInvoiceView)));
        }

        public static User CurrentUser { get; private set; }
        public static IInvoiceSerializer InvoiceSerializer { get; private set; }
        public static string ConfigurationDirectory { get { return Directory.CreateDirectory("Config/").FullName;  } }
        public static FontFamily AppFont
        {
            get
            {
                if (fonts == null)
                {
                    fonts = new PrivateFontCollection();
                    byte[] fontData = Properties.Resources.LogoFont;
                    IntPtr fontPtr = System.Runtime.InteropServices.Marshal.AllocCoTaskMem(fontData.Length);
                    System.Runtime.InteropServices.Marshal.Copy(fontData, 0, fontPtr, fontData.Length);
                    uint dummy = 0;
                    fonts.AddMemoryFont(fontPtr, Properties.Resources.LogoFont.Length);
                    AddFontMemResourceEx(fontPtr, (uint)Properties.Resources.LogoFont.Length, IntPtr.Zero, ref dummy);
                    System.Runtime.InteropServices.Marshal.FreeCoTaskMem(fontPtr);
                }
                return fonts.Families[0];
            }
        }
        public static string InternalSoftwareName => "CashExpertByTamerlanR";


        private static void AddBindings()
        {
            UIModes mode = UISettings.Get().UIMode;

            if (Kernel.DependencyResolver == null) Kernel.DependencyResolver = new NinjectDependencyResolver();
            var kernel = Kernel.DependencyResolver.Kernel;

            if (mode == UIModes.TouchUI)
            {
                kernel.Bind<ICustomerListView>().To<FormCustomerListTouch>();
                kernel.Bind<IDecimalInputView>().To<FormDecimalInputTouch>();
                kernel.Bind<IFastGoodSelectionView>().To<FormFastGoodSelection>();
                kernel.Bind<IPriceCheckerView>().To<FormPriceCheckerTouch>();
                kernel.Bind<IProductListView>().To<FormProductListTouch>().InSingletonScope();
                kernel.Bind<IStringInputView>().To<FormStringInputTouch>();
                kernel.Bind<ISuspendedInvoiceView>().To<FormSuspendedInvoicesTouch>();
                kernel.Bind<IUserAuthenticationView>().To<FormUserAuthenticationTouch>();
                kernel.Bind<IRemainderCalculatorView>().To<FormRemainderCalculatorTouch>();
                kernel.Bind<IInvoiceView>().To<FormCrudInvoiceTouch>().InSingletonScope();
                kernel.Bind<ISessionReportView>().To<FormSessionReportTouch>();

                WindowsFormsSettings.TouchScaleFactor = 1.7F;
                WindowsFormsSettings.ScrollUIMode = ScrollUIMode.Touch;
                WindowsFormsSettings.TouchUIMode = TouchUIMode.True;
                WindowsFormsSettings.ShowTouchScrollBarOnMouseMove = true;
            }

            else
            {
                kernel.Bind<ICustomerListView>().To<FormCustomerList>();
                kernel.Bind<IDecimalInputView>().To<FormDecimalInput>();
                kernel.Bind<IFastGoodSelectionView>().To<FormFastGoodSelection>();
                kernel.Bind<IPriceCheckerView>().To<FormPriceChecker>();
                kernel.Bind<IProductListView>().To<FormProductList>().InSingletonScope();
                kernel.Bind<IStringInputView>().To<FormStringInput>();
                kernel.Bind<ISuspendedInvoiceView>().To<FormSuspendedInvoices>();
                kernel.Bind<IUserAuthenticationView>().To<FormUserAuthentication>();
                kernel.Bind<IRemainderCalculatorView>().To<FormRemainderCalculator>();
                kernel.Bind<IInvoiceView>().To<FormCrudInvoice>().InSingletonScope();
                kernel.Bind<ISessionReportView>().To<FormSessionReport>();
            }

            

            kernel.Bind<CustomerController>().To<CustomerController>();
            kernel.Bind<DecimalInputController>().To<DecimalInputController>();
            kernel.Bind<FastGoodSelectionController>().To<FastGoodSelectionController>();
            kernel.Bind<ProductListController>().To<ProductListController>().InSingletonScope();
            kernel.Bind<PriceCheckerController>().To<PriceCheckerController>();
            kernel.Bind<StringInputController>().To<StringInputController>();
            kernel.Bind<SuspendedInvoiceController>().To<SuspendedInvoiceController>();
            kernel.Bind<AuthenticationController>().To<AuthenticationController>();
            kernel.Bind<RemainderCalculatorController>().To<RemainderCalculatorController>();
            kernel.Bind<SessionReportController>().To<SessionReportController>();
        }
    }
}