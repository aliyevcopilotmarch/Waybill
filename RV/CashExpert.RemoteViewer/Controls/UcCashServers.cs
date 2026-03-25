using CashExpert.RemoteViewer.Forms;
using CashExpert.RemoteViewer.Models;
using DevExpress.XtraEditors;
using System;
using System.Drawing;

namespace CashExpert.RemoteViewer.Controls
{
    public partial class UcCashServers : UcBase
    {
        public delegate void ServerSelectedEventHandler(CashServer server);
        public event ServerSelectedEventHandler ServerSelected;

        public UcCashServers()
        {
            InitializeComponent();

            RefreshData();
        }

        private void RefreshData()
        {
            try
            {
                flow.Controls.Clear();
                var list = Config.Servers;
                foreach (var s in list)
                {
                    SimpleButton btn = new SimpleButton();
                    btn.Size = new Size(116, 52);
                    btn.Text = s.MachineName + "\n" + s.ServerAddress;
                    btn.Tag = s;
                    flow.Controls.Add(btn);
                    btn.Click += ServerClick;
                }
            }
            catch { }
        }

        private void ServerClick(object sender, EventArgs e)
        {
            ServerSelected?.Invoke((CashServer)(sender as SimpleButton).Tag);
        }

        private void OpenList(object sender, EventArgs e)
        {
            using (FormCashServers frm = new FormCashServers())
                frm.ShowDialog();

            RefreshData();
        }
    }
}
