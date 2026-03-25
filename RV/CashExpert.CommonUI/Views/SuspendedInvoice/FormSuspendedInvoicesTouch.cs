using CashExpert.CommonUI.Views.Abstract;
using CashExpert.CommonUI.Views.Shared;
using CashExpert.Core.Domain.Entities;
using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CashExpert.CommonUI.Views
{
    public partial class FormSuspendedInvoicesTouch : BaseView, ISuspendedInvoiceView
    {
        Invoice _x;
        Task<IEnumerable<Invoice>> func;

        public event ViewClosedEventHandler ViewClosed;

        public FormSuspendedInvoicesTouch()
        {
            InitializeComponent();
            DevExpress.XtraGrid.Localization.GridLocalizer.Active = new DevExpress.Localizations.GeorgiaGirdLocalizer();

            gridControl1.LevelTree.Nodes.Add("Details", gvDet);
        }

        private async void Loaded(object sender, EventArgs e)
        {
            gvInvs.ShowLoadingPanel();
            var x = await func;
            gridControl1.DataSource = x;
            gvInvs.HideLoadingPanel();
        }

        private void GetChildList(object sender, DevExpress.XtraGrid.Views.Grid.MasterRowGetChildListEventArgs e)
        {
            if (e.RowHandle < 0) return;
            Invoice inv = (Invoice)gvInvs.GetRow(e.RowHandle);
            e.ChildList = inv.Details;
        }
        private void GetRelationCount(object sender, DevExpress.XtraGrid.Views.Grid.MasterRowGetRelationCountEventArgs e)
        {
            e.RelationCount = 1;
        }
        private void GetRelationName(object sender, DevExpress.XtraGrid.Views.Grid.MasterRowGetRelationNameEventArgs e)
        {
            e.RelationName = "Details";
        }


        private void ButtonsClick(object sender, EventArgs e)
        {
            SimpleButton btn = sender as SimpleButton;
            if (btn == btnOk && gvInvs.FocusedRowHandle >= 0)
                _x = (Invoice)gvInvs.GetRow(gvInvs.FocusedRowHandle);

            Close();
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F1 && gvInvs.FocusedRowHandle >= 0)
            {
                if (gvInvs.GetMasterRowExpanded(gvInvs.FocusedRowHandle))
                    gvInvs.CollapseMasterRow(gvInvs.FocusedRowHandle);
                else
                    gvInvs.ExpandMasterRow(gvInvs.FocusedRowHandle);
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        public Invoice GetInvoice(Task<IEnumerable<Invoice>> func)
        {
            this.func = func;
            ShowDialog();
            return _x;
        }
        public void CloseView()
        {
            throw new NotImplementedException();
        }
    }
}
