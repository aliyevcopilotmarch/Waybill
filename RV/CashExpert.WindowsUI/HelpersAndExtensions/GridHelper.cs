using DevExpress.XtraGrid.Views.Grid;
using System;

namespace CashExpert.WindowsUI.HelpersAndExtensions
{
    //Created by Tamerlan Rustambeyli, 5/18/2018 10:35:12 AM
    public class GridHelper
    {
        public GridView GridView { get; private set; }
        public string ConfigFileName { get; private set; }

        public GridHelper(GridView grid, string configFileName)
        {
            this.GridView = grid;
            ConfigFileName = configFileName;

            grid.Layout += GridLayoutChanged;

            try
            {
                grid.RestoreLayoutFromXml(Program.ConfigurationDirectory + ConfigFileName);
            }
            catch { }
        }

        private void GridLayoutChanged(object sender, EventArgs e)
        {
            try
            {
                GridView.SaveLayoutToXml(Program.ConfigurationDirectory + ConfigFileName);
            }
            catch { }
        }
    }
}
