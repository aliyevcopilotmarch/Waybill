using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Registrator;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Base.Handler;

namespace CashExpert.CommonUI.Controls.Grid
{
    public class XGridViewInfoRegistrator : GridInfoRegistrator
	{
		public override string ViewName
		{
			get
			{
				return "MyGridView";
			}
		}
		public override BaseView CreateView(GridControl grid)
		{
			return new XGridView(grid as GridControl);
		}
		public override BaseViewHandler CreateHandler(BaseView view)
		{
			return new XGridHandler(view as XGridView);
		}
	}
}
