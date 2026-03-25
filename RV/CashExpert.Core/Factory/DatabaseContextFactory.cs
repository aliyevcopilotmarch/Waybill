using CashExpert.Core.DataAccess.SqlServer;
using System.Threading.Tasks;

namespace CashExpert.Core.Factory
{
    //Created by Tamerlan Rustambeyli, 5/19/2018 12:34:07 PM
    public class DatabaseContextFactory
    {
        public static Task<SqlUnitOfWork> CreateSqlDatabaseAsync(string connString)
        {
            return Task.Run(()=> 
            {
                return new SqlUnitOfWork(connString);
            });
        }
    }
}
