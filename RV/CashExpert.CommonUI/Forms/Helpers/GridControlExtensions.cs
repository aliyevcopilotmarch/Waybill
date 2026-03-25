using CashExpert.CommonUI.Controls;
using System.Threading.Tasks;

namespace DevExpress.XtraGrid.Views.Grid
{
    //Created by Tamerlan Rustambeyli, 5/18/2018 11:32:08 AM
    public static class GridControlExtensions
    {
        public async static void ShowToast(this GridControl grid, string text, int duration)
        {
            using (UcToast uc = new UcToast())
            {
                uc.ToastText = text;
                uc.Location = new System.Drawing.Point((grid.Width - uc.Width) / 2, (grid.Height - uc.Height) / 2);
                grid.Controls.Add(uc);
                uc.BringToFront();
                await Task.Delay(duration);
                grid.Controls.Remove(uc);
            }
        }
    }
}
