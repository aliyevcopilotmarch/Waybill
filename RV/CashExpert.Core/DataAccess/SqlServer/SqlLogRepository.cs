using CashExpert.Core.Domain.Abstract;
using CashExpert.Core.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CashExpert.Core.DataAccess.SqlServer
{
    //Created by Tamerlan Rustambeyli, 5/19/2018 4:23:23 PM
    public class SqlLogRepository : ILogRepository
    {
        SqlContext db;
        public SqlLogRepository(SqlContext db)
        {
            this.db = db;
        }

        public ActionLog FindById(object id)
        {
            throw new NotImplementedException();
        }
        public Task<IEnumerable<ActionLog>> GetAllAsync()
        {
            throw new NotSupportedException();
        }

        public Task SaveLogAsync(ActionLog log)
        {
            return Task.Run(()=> 
            {
                using (SqlConnection conn = new SqlConnection(db.ConnectionString))
                {
                    SqlCommand comm = new SqlCommand();
                    comm.CommandText = @"Insert Into Logs (LogDate, LogType, ComputerName, CashMachineID, LoggedUserName, Message) VALUES 
                                       (@LogDate, @LogType, @ComputerName, @CashMachineID, @LoggedUserName, @Message)";
                    comm.Connection = conn;
                    conn.Open();
                    comm.Parameters.AddWithValue("@LogDate", log.LogDate);
                    comm.Parameters.AddWithValue("@LogType", log.LogType);
                    comm.Parameters.AddWithValue("@ComputerName", log.ComputerName);
                    comm.Parameters.AddWithValue("@CashMachineID", log.CashMachineID);
                    comm.Parameters.AddWithValue("@LoggedUserName", log.LoggedUserName);
                    comm.Parameters.AddWithValue("@Message", log.Message);
                    comm.ExecuteNonQuery();
                }
            });
        }
    }
}
