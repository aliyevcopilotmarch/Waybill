using System;
using System.Data.SqlClient;
using System.IO;

namespace CashExpert.WindowsUI.Configuration
{
    //Created by Tamerlan Rustambeyli, 5/19/2018 11:49:19 AM
    public class DbSettings
    {
        private const string ConfigFileName = "DbSettings.json";
        private static DbSettings x;
        private DbSettings() { }

        public static DbSettings Get()
        {
            if (x == null)
            {
                x = new DbSettings();
                try
                {
#if !DEBUG
                    string json = File.ReadAllText(Program.ConfigurationDirectory /*+ ConfigFileName*/);
                    x = json.DeserializeAsJson<DbSettings>();
#else
                    throw new Exception();
#endif
                }
                catch { }
            }
            if (x == null) x = new DbSettings();
            return x;
        }
#if !DEBUG
        public string ServerName { get; set; } = @".";

        public string UserName { get; set; } = "admin";
        public string Password { get; set; } = "12345";
        public string DatabaseName { set; get; } = "CashExpert";
#else
        public string ServerName { get; set; } = @"SRV-140-44";
        public string UserName { get; set; } = "Admin";
        public string Password { get; set; } = "12345";
        public string DatabaseName { set; get; } = "CashExpertGeorgia";
#endif
        public string GetConnectionString()
        {
            try
            {
                return new SqlConnectionStringBuilder()
                {
                    InitialCatalog = DatabaseName,

                    UserID = UserName,
                    Password = Password,
                    DataSource = ServerName

                }.ToString();
            }
            catch { }
            return null;
        }

        public void Save()
        {
            var json = this.SerializeToJson();
            File.WriteAllText(Program.ConfigurationDirectory + ConfigFileName, json);
        }
    }
}
