using DevExpress.XtraEditors;
using System;

namespace CashExpert.CommonUI.Controls.TouchControls
{
    public partial class UcTouchKeyboard : UcTouchBase
    {
        public UcTouchKeyboard()
        {
            InitializeComponent();
        }

        private void ButtonsClick(object sender, EventArgs e)
        {
            SimpleButton btn = (SimpleButton)sender;
            //k.KeyDown(WindowsInput.Native.VirtualKeyCode.LSHIFT);


            //Line1
            if (btn == btn0) PressKey(WindowsInput.Native.VirtualKeyCode.NUMPAD0);
            else if (btn == btn1) PressKey(WindowsInput.Native.VirtualKeyCode.NUMPAD1);
            else if (btn == btn2) PressKey(WindowsInput.Native.VirtualKeyCode.NUMPAD2);
            else if (btn == btn3) PressKey(WindowsInput.Native.VirtualKeyCode.NUMPAD3);
            else if (btn == btn4) PressKey(WindowsInput.Native.VirtualKeyCode.NUMPAD4);
            else if (btn == btn5) PressKey(WindowsInput.Native.VirtualKeyCode.NUMPAD5);
            else if (btn == btn6) PressKey(WindowsInput.Native.VirtualKeyCode.NUMPAD6);
            else if (btn == btn7) PressKey(WindowsInput.Native.VirtualKeyCode.NUMPAD7);
            else if (btn == btn8) PressKey(WindowsInput.Native.VirtualKeyCode.NUMPAD8);
            else if (btn == btn9) PressKey(WindowsInput.Native.VirtualKeyCode.NUMPAD9);
            else if (btn == btnDash) PressKey(WindowsInput.Native.VirtualKeyCode.OEM_MINUS);
            else if (btn == btnBackspace) PressKey(WindowsInput.Native.VirtualKeyCode.BACK);

            //Line2
            else if (btn == btnQ) PressKey(WindowsInput.Native.VirtualKeyCode.VK_Q);
            else if (btn == btnW) PressKey(WindowsInput.Native.VirtualKeyCode.VK_W);
            else if (btn == btnE) PressKey(WindowsInput.Native.VirtualKeyCode.VK_E);
            else if (btn == btnR) PressKey(WindowsInput.Native.VirtualKeyCode.VK_R);
            else if (btn == btnT) PressKey(WindowsInput.Native.VirtualKeyCode.VK_T);
            else if (btn == btnY) PressKey(WindowsInput.Native.VirtualKeyCode.VK_Y);
            else if (btn == btnU) PressKey(WindowsInput.Native.VirtualKeyCode.VK_U);
            else if (btn == btnI) PressKey(WindowsInput.Native.VirtualKeyCode.VK_I);
            else if (btn == btnO) PressKey(WindowsInput.Native.VirtualKeyCode.VK_O);
            else if (btn == btnP) PressKey(WindowsInput.Native.VirtualKeyCode.VK_P);
            else if (btn == btnLeftBracle) PressKey(WindowsInput.Native.VirtualKeyCode.OEM_4);
            else if (btn == btnRightBracle) PressKey(WindowsInput.Native.VirtualKeyCode.OEM_6);

            //Line3
            else if (btn == btnA) PressKey(WindowsInput.Native.VirtualKeyCode.VK_A);
            else if (btn == btnS) PressKey(WindowsInput.Native.VirtualKeyCode.VK_S);
            else if (btn == btnD) PressKey(WindowsInput.Native.VirtualKeyCode.VK_D);
            else if (btn == btnF) PressKey(WindowsInput.Native.VirtualKeyCode.VK_F);
            else if (btn == btnG) PressKey(WindowsInput.Native.VirtualKeyCode.VK_G);
            else if (btn == btnH) PressKey(WindowsInput.Native.VirtualKeyCode.VK_H);
            else if (btn == btnJ) PressKey(WindowsInput.Native.VirtualKeyCode.VK_J);
            else if (btn == btnK) PressKey(WindowsInput.Native.VirtualKeyCode.VK_K);
            else if (btn == btnL) PressKey(WindowsInput.Native.VirtualKeyCode.VK_L);
            else if (btn == btnEnter) PressKey(WindowsInput.Native.VirtualKeyCode.RETURN);

            //Line4

            else if (btn == btnZ) PressKey(WindowsInput.Native.VirtualKeyCode.VK_Z);
            else if (btn == btnX) PressKey(WindowsInput.Native.VirtualKeyCode.VK_X);
            else if (btn == btnC) PressKey(WindowsInput.Native.VirtualKeyCode.VK_C);
            else if (btn == btnV) PressKey(WindowsInput.Native.VirtualKeyCode.VK_V);
            else if (btn == btnB) PressKey(WindowsInput.Native.VirtualKeyCode.VK_B);
            else if (btn == btnN) PressKey(WindowsInput.Native.VirtualKeyCode.VK_N);
            else if (btn == btnM) PressKey(WindowsInput.Native.VirtualKeyCode.VK_M);
            else if (btn == btnComma) PressKey(WindowsInput.Native.VirtualKeyCode.OEM_COMMA);
            else if (btn == btnDot) PressKey(WindowsInput.Native.VirtualKeyCode.DECIMAL);
            else if (btn == btnSlash) PressKey(WindowsInput.Native.VirtualKeyCode.OEM_2);

            //Line5
            else if (btn == btnSpace) PressKey(WindowsInput.Native.VirtualKeyCode.SPACE);
            //k.KeyUp(WindowsInput.Native.VirtualKeyCode.LSHIFT);
        }

        private void tableLayoutPanel1_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {

        }
    }
}
