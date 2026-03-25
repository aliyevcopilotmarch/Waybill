using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CashExpert.WindowsUI.Controls.AdminTabs
{
    public partial class UcDatabase : UcBase
    {
        public UcDatabase()
        {
            InitializeComponent();
        }

        private void DeleteAllInvoices(object sender, EventArgs e)
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                int count = DB.InvoiceRepository.GetAllInvoicesCount();
                var rs = Question($"{count} sayda sənəd silinəcəkdir, davam edilsin?!");
                if (rs != DialogResult.Yes) return;
                Cursor.Current = Cursors.WaitCursor;
                DB.InvoiceRepository.DeleteAllInvoices();
                Info("Bütün sənədlər silindi!");
            }
            catch(Exception ex)
            {
                Warning(ex.Message);
            }
            Cursor.Current = Cursors.Default;
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            try
            {

                var rs = Question($"Bütün məlumat bazasını təmizləmək istədiyinizdən əminsiniz?!");
                if (rs != DialogResult.Yes) return;
                Cursor.Current = Cursors.WaitCursor;
                DB.EraseDatabase();
                Info("Məlumat bazası təmizləndi!");
            }
            catch (Exception ex)
            {
                Warning(ex.Message);
            }
            Cursor.Current = Cursors.Default;
        }
    }
}
