using System.Windows.Forms;
using WindowsInput;

namespace CashExpert.CommonUI.Controls.TouchControls
{
    public partial class UcTouchBase : UserControl
    {
        IKeyboardSimulator k;
        public UcTouchBase()
        {
            InitializeComponent();
            k = new InputSimulator().Keyboard;
           
        }

        protected void PressKey(WindowsInput.Native.VirtualKeyCode key, bool shiftPressed)
        {
            if(shiftPressed)
            {
                k.KeyDown(WindowsInput.Native.VirtualKeyCode.SHIFT);
                k.KeyPress(key);
                k.KeyUp(WindowsInput.Native.VirtualKeyCode.SHIFT);
            }
            else
            {
                k.KeyUp(WindowsInput.Native.VirtualKeyCode.SHIFT);
                k.KeyPress(key);
            }
        }

        protected void PressKey(WindowsInput.Native.VirtualKeyCode key)
        {
            k.KeyPress(key);
            
        }
    }
}
