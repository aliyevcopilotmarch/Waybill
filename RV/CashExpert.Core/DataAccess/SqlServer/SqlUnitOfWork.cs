using CashExpert.Core.Domain.Abstract;
using CashExpert.Core.Domain.Entities;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace CashExpert.Core.DataAccess.SqlServer
{
    //Created by Tamerlan Rustambeyli, 5/5/2018 11:22:55 AM
    public class SqlUnitOfWork : IUnitOfWork
    {
        public string ConnectionString { get; private set; }
        private SqlContext context;
        private Settings settings = null;

        private Queue<SqlCommand> queuedCommands = new Queue<SqlCommand>();

        public SqlUnitOfWork(string connectionString)
        {
            ConnectionString = connectionString;
            context = new SqlContext(this);
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(ConnectionString);
            //new SqlDatabaseCreator(builder.DataSource, builder.UserID, builder.Password, builder.InitialCatalog).CreateIfNotExists();

            using (SqlConnection conn = new SqlConnection(connectionString)) conn.Open();
        }

        public IProductRepository ProductRepository { get { return new SqlProductRepository(context); } }
        public ICustomerRepository CustomerRepository { get { return new SqlCustomerRepository(context); } }
        public IDiscountForAmountRepository DiscountForAmountRepository { get { return new SqlDiscountForAmountRepository(context); } }
        public IUserRepository UserRepository { get { return new SqlUserRepository(context); } }
        public IInvoiceRepository InvoiceRepository { get { return new SqlInvoiceRepository(context); } }
        public IShortcutProductRepository ShortcutProductRepository { get { return new SqlShortcutProductRepository(context); } }
        public ILogRepository LogRepository { get { return new SqlLogRepository(context); } }
        public Settings Settings { get { if (settings == null)  settings = new SqlSettingsRepository(context).GetSettings(); return settings; } }


        public void AddCommandToQueue(SqlCommand comm)
        {
            queuedCommands.Enqueue(comm);
        }
        public void SaveChanges()
        {
            //using (SqlConnection conn = new SqlConnection(ConnectionString))
            //{
            //    conn.Open();
            //    var tr = conn.BeginTransaction();
            //    try
            //    {
            //        while (queuedCommands.Count > 0)
            //        {
            //            var c = queuedCommands.Dequeue();
            //            c.Connection = conn;
            //            c.Transaction = tr;
            //            c.ExecuteNonQuery();
            //        }
            //        tr.Commit();
            //    }
            //    catch (Exception ex)
            //    {
            //        if (tr != null) tr.Rollback();
            //        Logger.WriteTextAsync("Bazaya yazmağa cəhd, XƏTA: " + ex.Message);
            //        throw ex;
            //    }
            //}
        }
        public void EraseDatabase()
        {
            using (SqlConnection cnn = new SqlConnection(ConnectionString))
            {
                cnn.Open();
                new SqlCommand("EXEC EraseAllData", cnn).ExecuteNonQuery();
            }
        }
    }
}
