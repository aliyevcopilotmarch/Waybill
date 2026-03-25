using DevExpress.XtraEditors;
using System;

namespace CashExpert.CommonUI.Controls.TouchControls
{
    public partial class UcTouchNumpad : UcTouchBase
    {
        public UcTouchNumpad()
        {
            InitializeComponent();
        }

        private void ButtonsClick(object sender, EventArgs e)
        {
            SimpleButton btn = (SimpleButton)sender;

            if (btn == btn0) PressKey(WindowsInput.Native.VirtualKeyCode.NUMPAD0);
            else if (btn == btn0) PressKey(WindowsInput.Native.VirtualKeyCode.NUMPAD0);
            else if (btn == btn1) PressKey(WindowsInput.Native.VirtualKeyCode.NUMPAD1);
            else if (btn == btn2) PressKey(WindowsInput.Native.VirtualKeyCode.NUMPAD2);
            else if (btn == btn3) PressKey(WindowsInput.Native.VirtualKeyCode.NUMPAD3);
            else if (btn == btn4) PressKey(WindowsInput.Native.VirtualKeyCode.NUMPAD4);
            else if (btn == btn5) PressKey(WindowsInput.Native.VirtualKeyCode.NUMPAD5);
            else if (btn == btn6) PressKey(WindowsInput.Native.VirtualKeyCode.NUMPAD6);
            else if (btn == btn7) PressKey(WindowsInput.Native.VirtualKeyCode.NUMPAD7);
            else if (btn == btn8) PressKey(WindowsInput.Native.VirtualKeyCode.NUMPAD8);
            else if (btn == btn9) PressKey(WindowsInput.Native.VirtualKeyCode.NUMPAD9);
            else if (btn == btnDot) PressKey(WindowsInput.Native.VirtualKeyCode.DECIMAL);
            else if (btn == btnBackspace) PressKey(WindowsInput.Native.VirtualKeyCode.BACK);
        }
    }
}
