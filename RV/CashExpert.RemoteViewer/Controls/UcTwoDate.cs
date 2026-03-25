using DevExpress.Data.Filtering;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Windows.Forms;

namespace CashExpert.RemoteViewer.Controls
{
    public partial class UcTwoDate : UserControl
    {
        public UcTwoDate()
        {
            InitializeComponent();

            dt1.EditValue = DateTime.Today;
            dt2.EditValue = DateTime.Today.AddHours(23).AddMinutes(23);
        }

        public DateTime? Date1 => (DateTime?)dt1.EditValue;
        public DateTime? Date2 => (DateTime?)dt2.EditValue;

        private void ButtonsClick(object sender, EventArgs e)
        {
            if (SourceControl == null || DateColumn == null) return;

            SimpleButton btn = sender as SimpleButton;
            //if (btn == btnSearch && ControlButtonClicked != null) ControlButtonClicked(ControlButton.Search);
            //if (btn == btnClear && ControlButtonClicked != null) ControlButtonClicked(ControlButton.Clear);

            if (btn == btnSearch)
            {
                BinaryOperator op1 = new BinaryOperator(DateColumn.FieldName, Date1 ?? DateTime.Now.AddYears(-10), BinaryOperatorType.GreaterOrEqual);
                BinaryOperator op2 = new BinaryOperator(DateColumn.FieldName, Date2 ?? DateTime.Today.AddHours(23), BinaryOperatorType.LessOrEqual);
                var xx = new GroupOperator(GroupOperatorType.And, op1, op2);
                DateColumn.FilterInfo = new DevExpress.XtraGrid.Columns.ColumnFilterInfo(xx.ToString());
            }
            else if(btn == btnClear)
            {
                DateColumn.ClearFilter();
            }
        }

        public GridView SourceControl { set; get; }
        public GridColumn DateColumn { get; set; }
    }
}
