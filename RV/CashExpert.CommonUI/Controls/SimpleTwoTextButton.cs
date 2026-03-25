using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CashExpert.CommonUI.Controls
{
    //Created by Tamerlan Rustambeyli, 5/14/2018 3:31:03 PM
    [ToolboxItem(true)]
    public class SimpleTwoTextButton : SimpleButton
    {
        public SimpleTwoTextButton()
        {
            AllowFocus = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            //Brush br = new SolidBrush(ForeColor);
            //e.Graphics.DrawString(Text, Font, br, new Point(Width - 40, Height - 40));

            SizeF size = e.Graphics.MeasureString(Label, Font);

            int x = (int)(Width - size.Width - 8);
            int y = (int)(Height - size.Height - 8);

            Skin currentSkin = CommonSkins.GetSkin(UserLookAndFeel.Default);
            SkinElement element = currentSkin[CommonSkins.SkinButton];
            Color color = element.GetAppearanceDefault().ForeColor;

            SolidBrush brush = new SolidBrush(color);

            Font font = new Font(Font.Name, 11, FontStyle.Bold);

            e.Graphics.DrawString(Label, font, brush, x, y);
        }

        public string Label { get; set; }
    }
}
