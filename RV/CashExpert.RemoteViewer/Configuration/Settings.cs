using CashExpert.RemoteViewer.Models;
using System;
using System.Collections.Generic;
using System.IO;

namespace CashExpert.RemoteViewer.Configuration
{
    //Created by Tamerlan Rustambeyli, 5/24/2018 9:51:00 AM
    public class Settings
    {
        private const string ConfigFileName = "Config.json";
        private static Settings x;

        private Settings()
        {
            Servers = new List<CashServer>();
        }

        public static Settings Get()
        {
            if (x == null)
            {
                try
                {
                    string json = File.ReadAllText(Program.ConfigurationDirectory + ConfigFileName);
                    x = json.DeserializeAsJson<Settings>();
                }
                catch { }
            }
            if (x == null) x = new Settings();
            return x;
        }

        public void Save()
        {
            string json = this.SerializeToJson();
            File.WriteAllText(Program.ConfigurationDirectory + ConfigFileName, json);
        }
       

        public List<CashServer> Servers { get; set; }
        public int FirstTabSplitterPosition { get; set; } = 380;
        public bool FirstTabIsHorizontal { set; get; } = false;
    }
}
