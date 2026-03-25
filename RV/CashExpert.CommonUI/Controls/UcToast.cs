using System.Windows.Forms;

namespace CashExpert.CommonUI.Controls
{
    public partial class UcToast : UserControl
    {
        public UcToast()
        {
            InitializeComponent();

            labelControl1.Text = "Line1 tezt\nLine2 long long text\nDopdopopopopas";
        }

        public string ToastText { get { return labelControl1.Text; } set { labelControl1.Text = value; } }


    }
}
