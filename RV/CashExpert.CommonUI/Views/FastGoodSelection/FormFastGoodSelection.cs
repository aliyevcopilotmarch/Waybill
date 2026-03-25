using CashExpert.CommonUI.Controls;
using CashExpert.CommonUI.Views.Abstract;
using CashExpert.CommonUI.Views.Shared;
using CashExpert.Core.Domain.Entities;
using DevExpress.XtraBars.Ribbon;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CashExpert.CommonUI.Views
{
    public partial class FormFastGoodSelection : BaseView, IFastGoodSelectionView
    {
        public event ViewClosedEventHandler ViewClosed;
        Task<IEnumerable<ShortcutGroup>> task;
        string _bc;

        public FormFastGoodSelection()
        {
            InitializeComponent();
        }

        private async void Loaded(object sender, EventArgs e)
        {
            FlowLayoutPanel flow = null;
            BackstageViewTabItem tab = null;

            var groups = await task;

            foreach (var gr in groups)
            {
                tab = new BackstageViewTabItem();
                BackstageViewClientControl client = new BackstageViewClientControl();

                tab.Caption = backstageViewControl1.Items.Count + ". " + gr.Name;
                tab.Tag = gr;

                backstageViewControl1.Controls.Add(client);
                backstageViewControl1.Items.Add(tab);

                tab.ContentControl = client;
                tab.Tag = gr;

                flow = new FlowLayoutPanel();
                client.Controls.Add(flow);

                client.Dock = DockStyle.Fill;
                flow.Dock = DockStyle.Fill;

                foreach (var item in gr.Items)
                {
                    SimpleTwoTextButton btn = new SimpleTwoTextButton();
                    btn.Label = item.KeyChar.ToString().ToUpper();
                    btn.Size = new Size(150, 70);
                    btn.Text = item.ProductName;
                    btn.Tag = item.Barcode;
                    btn.Click += ButtonsClick;
                    flow.Controls.Add(btn);
                }
            }
            if (backstageViewControl1.Items.Count > 0)
            {
                backstageViewControl1.SelectedTabIndex = 0;
                if (groups.Count() > 0) backstageViewControl1.SelectedTab.ContentControl.Controls[0].Select();
            }
        }
        private void ButtonsClick(object sender, EventArgs e)
        {
            SimpleTwoTextButton btn = sender as SimpleTwoTextButton;
            _bc = btn.Tag.ToString();
            Close();
        }
        private void Pressed(object sender, KeyPressEventArgs e)
        {
            if(!char.IsControl(e.KeyChar))
            {
                if (char.IsDigit(e.KeyChar))
                {
                    backstageViewControl1.SelectedTabIndex = Convert.ToInt32(e.KeyChar.ToString());
                    backstageViewControl1.SelectedTab.ContentControl.Controls[0].Select();
                }
                else if(char.IsLetter(e.KeyChar))
                {
                    //ShortcutGroup gr = (ShortcutGroup)backstageViewControl1.SelectedTab.ContentControl.Tag;
                    FlowLayoutPanel pnl = (FlowLayoutPanel) backstageViewControl1.SelectedTab.ContentControl.Controls[0];
                    pnl.Controls.OfType<SimpleTwoTextButton>().FirstOrDefault(x => x.Label == e.KeyChar.ToString().ToUpper())?.PerformClick();
                }
            }
        }

        public string ShowView(Task<IEnumerable<ShortcutGroup>> task)
        {
            this.task = task;
            ShowDialog();
            return _bc;
        }

        public void CloseView()
        {
            Close();
        }
    }
}
