using CashExpert.WindowsUI.Models;
using System;
using System.Collections.Generic;
using System.IO;

namespace CashExpert.WindowsUI.Configuration
{
    //Created by Tamerlan Rustambeyli, 5/9/2018 11:11:30 AM
    public enum UIModes { StandartUI = 1, TouchUI = 2 }

    public class UISettings
    {
        private static UISettings x;
        private const string ConfigFileName = "UIConfig.json";

        private UISettings()
        {
            //if (MenuConfiguration == null) MenuConfiguration = new Dictionary<DisplayMenus, MenuConfig>();

            //MenuConfiguration.Add(DisplayMenus.NewSelling, new MenuConfig { Shortcut=new ShortcutKey { Key = Keys.F12, Text = "F12" },  });
        }

        public static UISettings Get()
        {
            if (x == null)
            {
                try
                {
                    var json = File.ReadAllText(Program.ConfigurationDirectory + ConfigFileName);
                    x = json.DeserializeAsJson<UISettings>();
                }
                catch { }
                if (x == null) x = new UISettings();
            }
            return x;
        }

        public bool SaveProductListState { get; set; } = true;
        public string Theme { get; set; } = "Office 2010 Blue";
        public int VerticalSplitterPosition { get; set; } = 380;
        public int HorizontalSplitterPosition { get; set; } = 380;
        public UIModes UIMode { get; set; } = UIModes.StandartUI;
        public List<MenuConfig> MenuConfiguration { get; set; }

        public void Save()
        {
            var json = this.SerializeToJson();
            File.WriteAllText(Program.ConfigurationDirectory + ConfigFileName, json);
        } 
        public void ResetMenuConfiguration()
        {
            MenuConfiguration = null;
            Save();
        }
    }
}
