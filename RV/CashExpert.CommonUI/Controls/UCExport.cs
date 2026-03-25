using DevExpress.XtraGrid;
using DevExpress.XtraPrinting;
using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace CashierRemoteViewer.Controls
{
    public partial class UCExport : UserControl
    {
        public UCExport()
        {
            InitializeComponent();
        }

        public GridControl SourceControl
        {
            set; get;
        }

        private void MenuItemsClick(object sender, EventArgs e)
        {
            if (SourceControl == null) return;
            String path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/CashExpert/Exports/";
            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);

            ToolStripMenuItem menu = (ToolStripMenuItem)sender;
            string file = path + "Export " + DateTime.Now.ToString("dd-MM-yyyy HH-mm-ss");

            if(menu == menuExcel)
            {
                file += ".xlsx";
                SourceControl.ExportToXlsx(file); 
            }
            else if(menu == menuPdf)
            {
                file += ".pdf";
                SourceControl.ExportToPdf(file);
            }
            else if(menu == menuHtml)
            {
                file += ".html";
                SourceControl.ExportToHtml(file);
            }
            else if(menu == menuText)
            {
                file += ".txt";
                TextExportOptions op = new TextExportOptions();
                op.Encoding = Encoding.Unicode;
                op.Separator = ", ";
                SourceControl.ExportToText(file, op);
            }
            if (File.Exists(file)) Process.Start(file);
        }

        private void ButtonClick(object sender, EventArgs e)
        {
            contextMenuStrip1.Show(Cursor.Position);
        }
    }
}
