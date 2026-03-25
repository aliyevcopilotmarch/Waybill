using CashExpert.Core.Domain.Abstract;
using System.Data.SqlClient;

namespace CashExpert.Core.DataAccess.SqlServer
{
    //Created by Tamerlan Rustambeyli, 5/5/2018 11:38:06 AM
    public class SqlContext
    {
        SqlUnitOfWork db;

        public SqlContext(SqlUnitOfWork db)
        {
            this.db = db;
            UnitOfWork = db;
            ConnectionString = db.ConnectionString;
        }

        public string ConnectionString { get; private set; }

        public void AddCommandToTransaction(SqlCommand cmd) => db.AddCommandToQueue(cmd); 

        //public SqlCommand GetCommand()
        //{
        //    return db.GetCommand();
        //}
        //public SqlCommand GetCommand(string sql)
        //{
        //    var c = GetCommand();
        //    c.CommandText = sql;
        //    return c;
        //}

        //public SqlDataReader GetSqlDataReader(string sql)
        //{
        //    var c = GetCommand();
        //    c.CommandText = sql;
        //    return GetSqlDataReader(c);
        //}
        //public SqlDataReader GetSqlDataReader(SqlCommand command)
        //{
        //    command.Connection = db.Connection;
        //    return command.ExecuteReader();
        //}
        //public T GetScaler<T>(string sql)
        //{
        //    var r = GetSqlDataReader(sql);
        //    r.Read();
        //    var x = (T)r[0];
        //    r.Close();
        //    return x;
        //}

        public IUnitOfWork UnitOfWork { get; private set; }
    }
}
