using CashExpert.WindowsUI.Models;
using System.Collections.Generic;
using System.Windows.Forms;

namespace CashExpert.WindowsUI.Controls
{
    public partial class UcKeySelector : UserControl
    {
        public UcKeySelector()
        {
            InitializeComponent();

            List<ShortcutKey> keys = new List<ShortcutKey>();

            for (var i = Keys.F1; i < Keys.F12; i++) keys.Add(new ShortcutKey { Key = i, Text = i.ToString() });

            for (var i = Keys.F1; i < Keys.F12; i++) keys.Add(new ShortcutKey { Key = Keys.Control | i, Text = "Ctrl-" + i });

            for (var i = Keys.A; i < Keys.Z; i++) keys.Add(new ShortcutKey { Key = Keys.Control | i, Text = "Ctrl-" + i });

            for (var i = Keys.F1; i < Keys.F12; i++) keys.Add(new ShortcutKey { Key = Keys.Shift | i, Text = "Shift-" + i });

            for (var i = Keys.F1; i < Keys.F12; i++) keys.Add(new ShortcutKey { Key = Keys.Control | Keys.Shift | i, Text = "Ctrl-Shift-" + i });

            lookUpEdit1.Properties.DataSource = keys;
        }

        //public Keys? Shortcut
        //{
        //    get { return lookUpEdit1.GetSelectedDataRow() ((ShortcutKey)lookUpEdit1.GetSelectedDataRow()).Key; }
        //    set { lookUpEdit1.EditValue = value?.Key; }
        //}
    }
}
