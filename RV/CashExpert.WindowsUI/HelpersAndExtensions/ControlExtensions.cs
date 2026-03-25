using DevExpress.XtraEditors;
using System.Threading.Tasks;

namespace System.Windows.Forms
{
    //Created by Tamerlan Rustambeyli, 5/21/2018 6:36:23 PM
    public static class ControlExtensions
    {
        public async static void FlipFlop(this LabelControl c, int count, int duration = 1000)
        {
            var old = c.Text;
            await Task.Delay(400);
            c.Text = null;
            for (int i = 0; i < count; i++)
            {
                await Task.Delay(duration);
                c.Text = i % 2 == 0 ? old : null;
            }
            c.Text = old;
        }
        public async static void FlipFlop(this Control c, int count, int duration = 1000)
        {
            await Task.Delay(400);
            c.Visible = false;
            for (int i = 0; i < count; i++)
            {
                await Task.Delay(duration);
                c.Visible = !c.Visible;
            }
            c.Visible = true;
        }
    }
}
