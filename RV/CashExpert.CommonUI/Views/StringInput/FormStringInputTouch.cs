using CashExpert.CommonUI.Views.Abstract;
using CashExpert.CommonUI.Views.Shared;
using DevExpress.XtraEditors;
using System;

namespace CashExpert.CommonUI.Views
{
    public partial class FormStringInputTouch : ToolView, IStringInputView
    {
        string _value = null;
        bool acceptEmpty = false;

        public event ViewClosedEventHandler ViewClosed;

        public FormStringInputTouch()
        {
            InitializeComponent();
        }

        private void ButtonsClick(object sender, EventArgs e)
        {
            SimpleButton btn = sender as SimpleButton;
            if (btn == btnOk)
            {
                if(!acceptEmpty && txt.Text.IsEmpty()) { Shake(); return; }
                _value = txt.Text;
            }
            Close();
        }
        public string GetString(string caption, string defaultValue, bool acceptEmpty, bool useSystemPasswordChar = false)
        {
            txt.Properties.UseSystemPasswordChar = useSystemPasswordChar;
            txt.Text = defaultValue;
            Text = caption;
            this.acceptEmpty = acceptEmpty;
            ShowDialog();
            return _value;
        }

        public void CloseView()
        {
            Close();
        }
    }
}
