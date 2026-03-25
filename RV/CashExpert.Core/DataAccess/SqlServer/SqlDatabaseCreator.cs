using System;
using System.Data.SqlClient;
using System.IO;
using System.Reflection;

namespace CashExpert.Core.DataAccess.SqlServer
{
    //Created by Tamerlan Rustambeyli, 5/19/2018 10:05:48 AM
    public class SqlDatabaseCreator
    {
        public readonly string DatabaseName;

        public string ServerAddress { get; private set; }
        public string Username { get; private set; }
        public string Password { get; private set; }

        public SqlDatabaseCreator(string server, string username, string password, string databaseName)
        {
            ServerAddress = server;
            Username = username;
            Password = password;
            DatabaseName = databaseName;
        }

        public void CreateIfNotExists()
        {
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder();
            builder.DataSource = ServerAddress;
            builder.UserID = Username;
            builder.Password = Password;
            builder.InitialCatalog = "master";


            string path = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            
            using (SqlConnection conn = new SqlConnection(builder.ToString()))
            {
                SqlCommand comm = new SqlCommand($"select DB_ID('{DatabaseName}')", conn);
                conn.Open();
                var id = comm.ExecuteScalar();
                if (id != null && id != DBNull.Value) return;

                string sql = $@"CREATE DATABASE [{DatabaseName}]
                         CONTAINMENT = NONE
                         ON  PRIMARY 
                         ( NAME = N'{DatabaseName}', FILENAME = N'{path}\{DatabaseName}.mdf' , SIZE = 19456KB , MAXSIZE = UNLIMITED, FILEGROWTH = 1024KB )
                            LOG ON 
                         ( NAME = N'{DatabaseName}_log', FILENAME = N'{path}\{DatabaseName}_log.ldf' , SIZE = 39296KB , MAXSIZE = 2048GB , FILEGROWTH = 10%)";

                comm = new SqlCommand(sql, conn);
                comm.ExecuteNonQuery();
            }

            builder.InitialCatalog = DatabaseName;
            using (SqlConnection conn = new SqlConnection(builder.ToString()))
            {
                var queries = Resources.SqlQueries.GenerateDatabase.Split(new[] { "GO" }, StringSplitOptions.RemoveEmptyEntries);
                conn.Open();
                var transaction = conn.BeginTransaction();
                foreach(var sql in queries)
                {
                    SqlCommand comm = new SqlCommand(sql, conn);
                    comm.Transaction = transaction;
                    comm.ExecuteNonQuery();
                }
                transaction.Commit();
            }
        }
    }
}
