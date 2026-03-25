using System.Data.SqlClient;

namespace CashExpert.RemoteViewer.Models
{
    //Created by Tamerlan Rustambeyli, 5/24/2018 9:51:26 AM
    public class CashServer
    {
        public string MachineName { get; set; }
        public string ServerAddress { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string DatabaseName { get; set; } = "CashExpert";

        string conn = null;
        public string GetConnectionString()
        {
            if (conn == null)
            {
                SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder();
                builder.DataSource = ServerAddress;
                builder.InitialCatalog = DatabaseName;
                builder.UserID = Username;
                builder.Password = Password;
                builder.Pooling = true;
                builder.MultipleActiveResultSets = true;
                conn = builder.ToString();
            }
            return conn;
        }
    }
}
