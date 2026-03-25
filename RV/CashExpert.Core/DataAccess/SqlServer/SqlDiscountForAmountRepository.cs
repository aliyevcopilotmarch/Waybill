using CashExpert.Core.Domain.Abstract;
using CashExpert.Core.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace CashExpert.Core.DataAccess.SqlServer
{
    //Created by Tamerlan Rustambeyli, 5/7/2018 1:17:06 PM
    public class SqlDiscountForAmountRepository : IDiscountForAmountRepository
    {
        SqlContext db;
        public SqlDiscountForAmountRepository(SqlContext db)
        {
            this.db = db;
        }

        public DiscountForAmount FindById(object id)
        {
            throw new NotImplementedException();
        }
        public Task<IEnumerable<DiscountForAmount>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public DiscountForAmount GetDiscountByAmount(decimal amount)
        {
            using(SqlConnection conn = new SqlConnection(db.ConnectionString))
            {
                conn.Open();
                SqlCommand comm = new SqlCommand("select TOP(1) * from DiscountForAmount where Amount <= @am order by Amount desc", conn);
                comm.Parameters.AddWithValue("@am", amount);
                var r = comm.ExecuteReader();
                if(r.Read())
                {
                    var x = GetFromReader(r);
                    r.Close();
                    return x;
                }
                return null;
            }
        }

        private DiscountForAmount GetFromReader(SqlDataReader r)
        {
            return new DiscountForAmount
            {
                Amount = r.GetDecimal("Amount"),
                ApplyOnlyCustomers = r.GetBoolean("ApplyOnlyCustomers"),
                DiscountPercent = r.GetDecimal("DiscountPercent")
            };
        }
    }
}
