using System;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Registrator;

namespace CashExpert.CommonUI.Controls.Grid
{
	public class XGridControl : GridControl
	{
		protected override BaseView CreateDefaultView()
		{
			return CreateView("MyGridView");
		}
		protected override void RegisterAvailableViewsCore(InfoCollection collection)
		{
			base.RegisterAvailableViewsCore(collection);
			collection.Add(new XGridViewInfoRegistrator());
		}
	}
}
