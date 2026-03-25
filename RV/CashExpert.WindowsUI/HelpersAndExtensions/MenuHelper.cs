using CashExpert.WindowsUI.Models;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CashExpert.WindowsUI.HelpersAndExtensions
{
    //Created by Tamerlan Rustambeyli, 5/17/2018 3:26:06 PM
    public class MenuHelper
    {
        public static void ApplyConfiguration(RibbonControl ribbon, IEnumerable<MenuConfig> configs)
        {
            if (configs == null) return;
            foreach (BarItem item in ribbon.Manager.Items)
            {
                if (item == null || item.Caption.IsEmpty()) continue;

                var config = configs.FirstOrDefault(x => x.MenuName == item.Name);
                if (config == null) return;

                item.Caption = config.MenuText;
                item.ItemShortcut = new BarShortcut(config.Shortcut.Key);

                if (item.Name == "menuOpenSettings") continue;
                item.Visibility = config.Visible ? BarItemVisibility.Always : BarItemVisibility.Never;
            }
        }
    }
}
