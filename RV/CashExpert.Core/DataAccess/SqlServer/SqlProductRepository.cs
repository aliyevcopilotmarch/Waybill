using CashExpert.Core.Domain.Abstract;
using CashExpert.Core.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace CashExpert.Core.DataAccess.SqlServer
{
    //Created by Tamerlan Rustambeyli, 5/5/2018 11:21:52 AM
    public class SqlProductRepository : IProductRepository
    {
        SqlContext db;
        public SqlProductRepository(SqlContext db)
        {
            this.db = db;
        }

        public Product FindByBarcode(string barcode)
        {
            using(SqlConnection conn = new SqlConnection(db.ConnectionString))
            {
                conn.Open();
                SqlCommand comm = new SqlCommand("Select * from Products where Barcode = @barcode", conn);
                comm.Parameters.AddWithValue("@barcode", barcode);
                var reader = comm.ExecuteReader();
                if (reader.Read())
                {
                    var x = GetFromReader(reader);
                    reader.Close();
                    return x;
                }
            }
            return null;
        }
        public Product FindById(object id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Product>> GetAllAsync()
        {
            return Task.Run(()=> 
            {
                return GetAll();
            });
        }
        public IEnumerable<Product> GetAll()
        {
            using (SqlConnection conn = new SqlConnection(db.ConnectionString))
            {
                conn.Open();
                int count = (int)new SqlCommand("Select count(ID) from Products", conn).ExecuteScalar();
                List<Product> products = new List<Product>(count);

                SqlCommand comm = new SqlCommand("Select * from Products", conn);
                var reader = comm.ExecuteReader();
                while (reader.Read()) products.Add(GetFromReader(reader));
                reader.Close();
                return products.AsEnumerable();
            }
        }

        private Product GetFromReader(SqlDataReader reader)
        {
            var p = new Product
            {
                AllowDiscount = Convert.ToBoolean(reader["AllowDiscount"]),
                Barcode = Convert.ToString(reader["Barcode"]),
                DiscountOnlyCustomers = Convert.ToBoolean(reader["DiscountOnlyCustomers"]),
                DiscountPercent = Convert.ToDecimal(reader["DiscountPercent"]),
                ID = Convert.ToInt32(reader["ID"]),
                MinAmountForBonus = Convert.ToDecimal(reader["MinAmountForBonus"]),
                Name = Convert.ToString(reader["Name"]),
                Price = Convert.ToDecimal(reader["Price"])
            };
            //p.IsWeight = db.UnitOfWork.Settings.GetSettings().WeightGoodPrefixes.Contains(p.Barcode.Substring(0, 2));
            return p;
        }
    }
}
