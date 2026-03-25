using DevExpress.XtraEditors;
using System;

namespace CashExpert.CommonUI.Controls.TouchControls
{
    public partial class UcTouchUpDown : UcTouchBase
    {
        public UcTouchUpDown()
        {
            InitializeComponent();
        }

        private void ButtoncClick(object sender, EventArgs e)
        {
            SimpleButton btn = (SimpleButton)sender;

            if (btn == btnUp) PressKey(WindowsInput.Native.VirtualKeyCode.UP);
            else PressKey(WindowsInput.Native.VirtualKeyCode.DOWN);
        }
    }
}
