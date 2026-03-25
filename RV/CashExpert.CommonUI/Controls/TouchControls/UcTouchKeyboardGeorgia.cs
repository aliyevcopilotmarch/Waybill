using DevExpress.XtraEditors;
using System;

namespace CashExpert.CommonUI.Controls.TouchControls
{
    public partial class UcTouchKeyboardGeorgia : UcTouchBase
    {
        bool shiftPressed=false;
        public UcTouchKeyboardGeorgia()
        {
            InitializeComponent();
        }

        private void ButtonsClick(object sender, EventArgs e)
        {
            SimpleButton btn = (SimpleButton)sender;
            
            if(btn == btnShift)
            {
                shiftPressed = !shiftPressed;
                if(shiftPressed)
                {
                    //PressKey(WindowsInput.Native.VirtualKeyCode.SHIFT);
                    btnW.Text = "ჭ";
                    btnR.Text = "ღ";
                    btnT.Text = "თ";
                    btnS.Text = "შ";
                    btnJ.Text = "ჟ";
                    btnL.Text = "₾";
                    btnZ.Text = "ძ";
                    btnC.Text = "ჩ";
                    btnN.Text = "N";


                    btnQ.Text = "";
                    btnE.Text = "";
                    btnY.Text = "";
                    btnU.Text = "";
                    btnI.Text = "";
                    btnO.Text = "";
                    btnP.Text = "";
                    btnA.Text = "";
                    btnD.Text = "";
                    btnF.Text = "";
                    btnG.Text = "";
                    btnH.Text = "";
                    btnK.Text = "";
                    btnX.Text = "";
                    btnV.Text = "";
                    btnB.Text = "";
                    btnM.Text = "";

                    //btnQ.Click -= ButtonsClick;
                    //btnE.Click -= ButtonsClick;
                    //btnY.Click -= ButtonsClick;
                    //btnU.Click -= ButtonsClick;
                    //btnI.Click -= ButtonsClick;
                    //btnO.Click -= ButtonsClick;
                    //btnP.Click -= ButtonsClick;
                    //btnA.Click -= ButtonsClick;
                    //btnD.Click -= ButtonsClick;
                    //btnF.Click -= ButtonsClick;
                    //btnG.Click -= ButtonsClick;
                    //btnH.Click -= ButtonsClick;
                    //btnK.Click -= ButtonsClick;
                    //btnX.Click -= ButtonsClick;
                    //btnV.Click -= ButtonsClick;
                    //btnB.Click -= ButtonsClick;
                    //btnM.Click -= ButtonsClick;
                }
                else
                {
                    //PressKey(WindowsInput.Native.VirtualKeyCode.SHIFT);
                    btnW.Text = "წ";
                    btnR.Text = "რ";
                    btnT.Text = "ტ";
                    btnS.Text = "ს";
                    btnJ.Text = "ჯ";
                    btnL.Text = "ლ";
                    btnZ.Text = "ზ";
                    btnC.Text = "ც";
                    btnN.Text = "ნ";

                    btnQ.Text = "ქ";
                    btnE.Text = "ე";
                    btnY.Text = "ყ";
                    btnU.Text = "უ";
                    btnI.Text = "ი";
                    btnO.Text = "ო";
                    btnP.Text = "პ";
                    btnA.Text = "ა";
                    btnD.Text = "დ";
                    btnF.Text = "ფ";
                    btnG.Text = "გ";
                    btnH.Text = "ჰ";
                    btnK.Text = "კ";
                    btnX.Text = "ხ";
                    btnV.Text = "ვ";
                    btnB.Text = "ბ";
                    btnM.Text = "მ";

                    //btnQ.Click += ButtonsClick;
                    //btnE.Click += ButtonsClick;
                    //btnY.Click += ButtonsClick;
                    //btnU.Click += ButtonsClick;
                    //btnI.Click += ButtonsClick;
                    //btnO.Click += ButtonsClick;
                    //btnP.Click += ButtonsClick;
                    //btnA.Click += ButtonsClick;
                    //btnD.Click += ButtonsClick;
                    //btnF.Click += ButtonsClick;
                    //btnG.Click += ButtonsClick;
                    //btnH.Click += ButtonsClick;
                    //btnK.Click += ButtonsClick;
                    //btnX.Click += ButtonsClick;
                    //btnV.Click += ButtonsClick;
                    //btnB.Click += ButtonsClick;
                    //btnM.Click += ButtonsClick;
                }
            }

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
            else if (btn == btnW) PressKey(WindowsInput.Native.VirtualKeyCode.VK_W, shiftPressed);
            else if (btn == btnE) PressKey(WindowsInput.Native.VirtualKeyCode.VK_E);
            else if (btn == btnR) PressKey(WindowsInput.Native.VirtualKeyCode.VK_R, shiftPressed);
            else if (btn == btnT) PressKey(WindowsInput.Native.VirtualKeyCode.VK_T, shiftPressed);
            else if (btn == btnY) PressKey(WindowsInput.Native.VirtualKeyCode.VK_Y);
            else if (btn == btnU) PressKey(WindowsInput.Native.VirtualKeyCode.VK_U);
            else if (btn == btnI) PressKey(WindowsInput.Native.VirtualKeyCode.VK_I);
            else if (btn == btnO) PressKey(WindowsInput.Native.VirtualKeyCode.VK_O);
            else if (btn == btnP) PressKey(WindowsInput.Native.VirtualKeyCode.VK_P);
            else if (btn == btnLeftBracle) PressKey(WindowsInput.Native.VirtualKeyCode.OEM_4);
            else if (btn == btnRightBracle) PressKey(WindowsInput.Native.VirtualKeyCode.OEM_6);

            //Line3
            else if (btn == btnA) PressKey(WindowsInput.Native.VirtualKeyCode.VK_A);
            else if (btn == btnS) PressKey(WindowsInput.Native.VirtualKeyCode.VK_S, shiftPressed);
            else if (btn == btnD) PressKey(WindowsInput.Native.VirtualKeyCode.VK_D);
            else if (btn == btnF) PressKey(WindowsInput.Native.VirtualKeyCode.VK_F);
            else if (btn == btnG) PressKey(WindowsInput.Native.VirtualKeyCode.VK_G);
            else if (btn == btnH) PressKey(WindowsInput.Native.VirtualKeyCode.VK_H);
            else if (btn == btnJ) PressKey(WindowsInput.Native.VirtualKeyCode.VK_J, shiftPressed);
            else if (btn == btnK) PressKey(WindowsInput.Native.VirtualKeyCode.VK_K);
            else if (btn == btnL) PressKey(WindowsInput.Native.VirtualKeyCode.VK_L, shiftPressed);
            else if (btn == btnEnter) PressKey(WindowsInput.Native.VirtualKeyCode.RETURN);

            //Line4
            
            else if (btn == btnZ) PressKey(WindowsInput.Native.VirtualKeyCode.VK_Z, shiftPressed);
            else if (btn == btnX) PressKey(WindowsInput.Native.VirtualKeyCode.VK_X);
            else if (btn == btnC) PressKey(WindowsInput.Native.VirtualKeyCode.VK_C, shiftPressed);
            else if (btn == btnV) PressKey(WindowsInput.Native.VirtualKeyCode.VK_V);
            else if (btn == btnB) PressKey(WindowsInput.Native.VirtualKeyCode.VK_B);
            else if (btn == btnN) PressKey(WindowsInput.Native.VirtualKeyCode.VK_N, shiftPressed);
            else if (btn == btnM) PressKey(WindowsInput.Native.VirtualKeyCode.VK_M);
            else if (btn == btnComma) PressKey(WindowsInput.Native.VirtualKeyCode.OEM_COMMA);
            else if (btn == btnDot) PressKey(WindowsInput.Native.VirtualKeyCode.DECIMAL);
            else if (btn == btnSlash) PressKey(WindowsInput.Native.VirtualKeyCode.OEM_2);

            //Line5
            else if (btn == btnSpace) PressKey(WindowsInput.Native.VirtualKeyCode.SPACE);
            //k.KeyUp(WindowsInput.Native.VirtualKeyCode.LSHIFT);
        }
        
    }
}
