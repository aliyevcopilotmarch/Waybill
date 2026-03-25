using CashExpert.Core.Domain.Abstract;
using CashExpert.Core.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace CashExpert.Core.DataAccess.SqlServer
{
    //Created by Tamerlan Rustambeyli, 5/7/2018 12:52:01 PM
    public class SqlCustomerRepository : ICustomerRepository
    {
        SqlContext db;
        public SqlCustomerRepository(SqlContext db)
        {
            this.db = db;
        }

        public Customer FindById(object id)
        {
            using (SqlConnection conn = new SqlConnection(db.ConnectionString))
            {
                conn.Open();
                SqlCommand comm = new SqlCommand("Select * from Customers where ID = @id", conn);
                comm.Parameters.AddWithValue("@id", id);
                var r = comm.ExecuteReader();
                if (r.Read())
                {
                    var c = GetFromReader(r);
                    r.Close();
                    return c;
                }
                return null;
            }
        }
        public Customer FindByCardNumber(string card)
        {
            using (SqlConnection conn = new SqlConnection(db.ConnectionString))
            {
                conn.Open();
                SqlCommand comm = new SqlCommand("Select * from Customers where BonusCardNumber = @card", conn);
                comm.Parameters.AddWithValue("@card", card);
                var r = comm.ExecuteReader();
                if (r.Read())
                {
                    var c = GetFromReader(r);
                    r.Close();
                    return c;
                }
                return null;
            }
        }
        public Task<IEnumerable<Customer>> GetAllAsync()
        {
            return Task.Run(()=> 
            {
                using (SqlConnection conn = new SqlConnection(db.ConnectionString))
                {
                    conn.Open();
                    SqlCommand comm = new SqlCommand("Select * from Customers order by FullName asc", conn);
                    List<Customer> list = new List<Customer>();
                    var r = comm.ExecuteReader();
                    while(r.Read())
                    {
                        list.Add(GetFromReader(r));
                    }
                    r.Close();
                    return list.AsEnumerable();
                }
            });
        }

        private Customer GetFromReader(SqlDataReader reader)
        {
            return new Customer
            {
                ID = Convert.ToInt32(reader["ID"]),
                FullName = Convert.ToString(reader["FullName"]),
                Phone = Convert.ToString(reader["Phone"]),
                InitialBonusScore = reader.GetDecimalOrNull("InitialBonusScore") ?? 0,
                BonusCardNumber = reader.GetString("BonusCardNumber"),
                DiscountCalculationPattern = reader.GetString("DiscountCalculationPattern"),
                DiscountPercent = reader.GetDecimalOrNull("DiscountPercent") ?? 0,
                MinAmountForBonus = reader.GetDecimalOrNull("MinAmountForBonus") ?? 0
            };

        }
    }
}
