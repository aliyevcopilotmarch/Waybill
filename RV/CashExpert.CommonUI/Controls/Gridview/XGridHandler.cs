using System;
using System.Windows.Forms;
using DevExpress.XtraGrid.Views.Grid;

namespace CashExpert.CommonUI.Controls.Grid
{
	public class XGridHandler : DevExpress.XtraGrid.Views.Grid.Handler.GridHandler
	{
		public XGridHandler(GridView gridView) : base(gridView)
		{
		}
	}
}
