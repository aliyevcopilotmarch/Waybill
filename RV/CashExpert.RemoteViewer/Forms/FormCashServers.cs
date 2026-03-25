using CashExpert.CommonUI.Forms;
using CashExpert.RemoteViewer.Configuration;
using CashExpert.RemoteViewer.Models;
using System;

namespace CashExpert.RemoteViewer.Forms
{
    public partial class FormCashServers : FormBase
    {
        public FormCashServers()
        {
            InitializeComponent();

            RefreshList();
        }

        public void RefreshList()
        {
            gridControl1.DataSource = null;
            gridControl1.DataSource = Settings.Get().Servers;
        }

        private void RemoveServer(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            int x = gv.FocusedRowHandle;
            if (x < 0) return;
            var rs = Question("Kassanı silmək istədiyinizdən əminsiniz?");
            if (rs != System.Windows.Forms.DialogResult.Yes) return;

            CashServer s = (CashServer)gv.GetRow(x);
            Settings.Get().Servers.Remove(s);
            Settings.Get().Save();
            RefreshList();
        }

        private void EditServer(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            int x = gv.FocusedRowHandle;
            if (x < 0) return;
            CashServer s = (CashServer)gv.GetRow(x);

            using (FormCrudCashServer frm = new FormCrudCashServer(s))
                frm.ShowDialog();

            RefreshList();
        }

        private void Add(object sender, EventArgs e)
        {
            using (FormCrudCashServer frm = new FormCrudCashServer(null))
                frm.ShowDialog();

            RefreshList();
        }
    }
}
