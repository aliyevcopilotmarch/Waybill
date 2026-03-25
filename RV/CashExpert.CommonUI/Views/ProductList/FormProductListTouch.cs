using CashExpert.CommonUI.Views.Abstract;
using CashExpert.CommonUI.Views.Shared;
using CashExpert.Core.Domain.Entities;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Controls;
using DevExpress.XtraLayout;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CashExpert.CommonUI.Views
{
    public partial class FormProductListTouch : BaseView, IProductListView
    {
        private static Product _data;
        private static FormProductList frm;
        TextEdit findPanel;
        static bool saveState = true;

        Task<IEnumerable<Product>> getListFunction;

        public event ViewClosedEventHandler ViewClosed;

        public FormProductListTouch()
        {
            InitializeComponent();
        }


        private async void Loaded(object sender, EventArgs e)
        {
            //Wait();
            gx.FindFilterText = null;
            var focused = gx.FocusedRowHandle;
            var first = gx.TopRowIndex;


            //gridControl1.Enabled = false;
            //gx.ShowLoadingPanel();
            gridControl1.DataSource = await getListFunction;
            //gx.HideLoadingPanel();
            //gridControl1.Enabled = true;
            gx.Focus();


            if (saveState)
            {
                gx.TopRowIndex = first;
                gx.FocusedRowHandle = focused;
                gx.SelectRow(focused);
            }

            //Default();
        }
        private void KeyPressed(object sender, KeyPressEventArgs e)
        {
            FocusSearchBar(e.KeyChar);
        }
        private void ButtonsClick(object sender, EventArgs e)
        {
            //SimpleButton btn = sender as SimpleButton;
            //if (btn == btnOk && gx.FocusedRowHandle >= 0) 
            //{
            //    _data = (Product)gx.GetRow(gx.FocusedRowHandle);
            //}
            //Close();
        }
        private void FormIsClosed(object sender, FormClosedEventArgs e)
        {
            colGoodName.ClearFilter();
            colBarcode.ClearFilter();
        }


        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter && gx.FocusedRowHandle >= 0) 
            {
                _data = (Product)gx.GetRow(gx.FocusedRowHandle);
                Close();
                return base.ProcessCmdKey(ref msg, keyData);
            }
            if (keyData == Keys.Back) FocusSearchBar(null);
            if (keyData == Keys.F1)
            {
                radioGroup1.SelectedIndex = 0;
            }
            else if (keyData == Keys.F2)
            {
                radioGroup1.SelectedIndex = 1;
            }
            if (keyData == Keys.F1 || keyData == Keys.F2) FocusFilterColumn(null, null);

            return base.ProcessCmdKey(ref msg, keyData);
        }
        private void FocusFilterColumn(object sender, EventArgs e)
        {
            //if (radioGroup1.SelectedIndex == 0)
            //{
            //    gx.OptionsFind.FindFilterColumns = "Name";
            //    gx.FindPanelFilterCondition = DevExpress.Data.Filtering.FilterCondition.Contains;
            //}
            //else
            //{
            //    gx.OptionsFind.FindFilterColumns = "Barcode";
            //    gx.FindPanelFilterCondition = DevExpress.Data.Filtering.FilterCondition.StartsWith;
            //}
            //if (radioGroup1.SelectedIndex == 0)
            //{
            //    gx.FocusedRowHandle = GridControl.AutoFilterRowHandle;
            //    gx.FocusedColumn = colGoodName;
            //    colBarcode.ClearFilter();
            //}
            //else
            //{
            //    gx.FocusedRowHandle = GridControl.AutoFilterRowHandle;
            //    gx.FocusedColumn = colBarcode;
            //    colGoodName.ClearFilter();
            //}
            //gx.Focus();
        }
        private void FocusSearchBar(char? data)
        {
            if (findPanel == null)
            {
                var search = gridControl1.Controls.OfType<FindControl>().First();
                var layout = search.Controls.OfType<LayoutControl>().First();
                findPanel = layout.Controls.OfType<MRUEdit>().First();
            }
            if (!findPanel.IsEditorActive)
            {
                if(data.HasValue && !char.IsControl(data.Value)) findPanel.Text += data.Value;
                findPanel.Select();
                findPanel.Select(findPanel.Text.Length, 0);
                SimulateKeyPress(WindowsInput.Native.VirtualKeyCode.END);
            }
            //if (data != null && !char.IsControl(data.Value)) FocusFilterColumn(null, null);
        }


        public Product ShowView(Task<IEnumerable<Product>> getListFunction)
        {
            _data = null;
            this.getListFunction = getListFunction;
            ShowDialog();
            return _data;
        }
        public void CloseView()
        {
            throw new NotImplementedException();
        }

        private async void RowClicked(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            if (e.RowHandle < 0) return;
            _data = (Product)gx.GetRow(e.RowHandle);
            await Task.Delay(20);
            Close();
        }
    }
}


