using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Windows.Forms;

namespace CashExpert.CommonUI.Controls
{
    public partial class UcGridPrinter : UserControl
    {
        public UcGridPrinter()
        {
            InitializeComponent();
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            SourceControl?.ShowPrintPreview();
        }

        public GridView SourceControl { set; get; }
    }
}
