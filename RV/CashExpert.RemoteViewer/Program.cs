using CashExpert.RemoteViewer.Forms;
using DevExpress.Localizations;
using DevExpress.LookAndFeel;
using DevExpress.XtraBars.Localization;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Localization;
using DevExpress.XtraPrinting.Localization;
using System;
using System.IO;
using System.Windows.Forms;

namespace CashExpert.RemoteViewer
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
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
            //DevExpress.UserSkins.BonusSkins.Register();

            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("az");
            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo("az");
            System.Threading.Thread.CurrentThread.CurrentUICulture.NumberFormat.NumberDecimalSeparator = ".";
            System.Threading.Thread.CurrentThread.CurrentCulture.NumberFormat.NumberDecimalSeparator = ".";


            UserLookAndFeel.Default.SkinName = "Office 2010 Blue";

            Application.Run(new FormMain());
        }

        public static string ConfigurationDirectory { get { return Directory.CreateDirectory("Config/").FullName; } }
    }
}
