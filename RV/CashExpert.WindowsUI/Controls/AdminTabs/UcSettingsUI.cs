using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraBars;
using CashExpert.WindowsUI.Models;
using DevExpress.XtraEditors;

namespace CashExpert.WindowsUI.Controls.AdminTabs
{
    public partial class UcSettingsUI : UcBase
    {
        public static RibbonControl ribbon;
        List<MenuConfig> list = new List<MenuConfig>();
        bool first = true;

        public UcSettingsUI()
        {
            InitializeComponent();
            comboUiMode.SelectedIndex = Settings.SettingsUI.UIMode == Configuration.UIModes.StandartUI ? 0 : 1;
        }

        private void Loaded(object sender, EventArgs e)
        {
            if (ribbon == null) return;
            BindShortcuts();

            List<BarItem> menus = new List<BarItem>();

            foreach (BarItem item in ribbon.Manager.Items)
            {
                if (item == null || item.Caption.IsEmpty()) continue;

                menus.Add(item);
                list.Add(new MenuConfig
                {
                    MenuName = item.Name,
                    MenuText = item.Caption,
                    Visible = item.Visibility == BarItemVisibility.Always,
                    Shortcut = new ShortcutKey { Key = item.ItemShortcut.Key }
                });
            }
            gridControl1.DataSource = list;
        }

        private void BindShortcuts()
        {
            List<ShortcutKey> keys = new List<ShortcutKey>();
            keys.Add(new ShortcutKey { Key = Keys.None, Text = "-Təyin olunmayıb-" });

            for (var i = Keys.F1; i <= Keys.F12; i++) keys.Add(new ShortcutKey { Key = i, Text = i.ToString() });

            keys.Add(new ShortcutKey() { Key = Keys.Delete, Text = "Delete" });
            keys.Add(new ShortcutKey() { Key = Keys.Back, Text = "Backspace" });

            for (var i = Keys.F1; i <= Keys.F12; i++) keys.Add(new ShortcutKey { Key = Keys.Control | i, Text = "Ctrl-" + i });

            for (var i = Keys.A; i <= Keys.Z; i++) keys.Add(new ShortcutKey { Key = Keys.Control | i, Text = "Ctrl-" + i });

            for (var i = Keys.F1; i <= Keys.F12; i++) keys.Add(new ShortcutKey { Key = Keys.Shift | i, Text = "Shift-" + i });

            for (var i = Keys.F1; i <= Keys.F12; i++) keys.Add(new ShortcutKey { Key = Keys.Control | Keys.Shift | i, Text = "Ctrl-Shift-" + i });

            for (var i = Keys.A; i <= Keys.Z; i++) keys.Add(new ShortcutKey { Key = Keys.Control | Keys.Shift | i, Text = "Ctrl-Shift-" + i });

            repositoryItemLookUpEdit1.DataSource = keys;

        }

        private void ButtonsClick(object sender, EventArgs e)
        {
            SimpleButton btn = sender as SimpleButton;
            var s = Settings.SettingsUI;

            if (btn == btnSave)
            {
                s.MenuConfiguration = list;
                s.Save();
                Info("Yadda saxlanıldı");
            }
            else if (btn == btnReset)
            {
                var rs = Question("Konfiqurasiyaları ilkin vəziyyətə qaytarmaq istədiyinizdən əminsiniz?");
                if (rs != DialogResult.Yes) return;
                s.ResetMenuConfiguration();
                Info("Proqram yenidən başladılacaqdır");
                Application.Restart();
            }
        }

        private void ChangeStyle(object sender, EventArgs e)
        {
            colMenuCaption.OptionsColumn.AllowEdit = checkEdit1.Checked;
        }

        private void UIModeChanged(object sender, EventArgs e)
        {
            if (first) { first = false; return; }
            Settings.SettingsUI.UIMode = comboUiMode.SelectedIndex == 0 ? Configuration.UIModes.StandartUI : Configuration.UIModes.TouchUI;
            Settings.SettingsUI.Save();
            Info("Dəyişikliyin effektiv olması üçün proqramı yenidən işə salın.");
        }

        private void gridControl1_Click(object sender, EventArgs e)
        {

        }
    }
}
