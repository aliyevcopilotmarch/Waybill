using CashExpert.Core.Domain.Abstract;
using CashExpert.Core.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace CashExpert.Core.DataAccess.SqlServer
{
    //Created by Tamerlan Rustambeyli, 5/7/2018 2:54:15 PM
    public class SqlUserRepository : IUserRepository
    {
        SqlContext db;
        public SqlUserRepository(SqlContext db)
        {
            this.db = db;
        }

        public User FindById(object id)
        {
            throw new NotImplementedException();
        }
        public User FindbyBarcode(string barcode)
        {
            SqlCommand comm = new SqlCommand("Select * from Users where barcode = @bc");
            comm.Parameters.AddWithValue("@bc", barcode);
            return CreateFromCommand(comm);
        }
        public User FindByUsername(string username, string password)
        {
            SqlCommand comm = new SqlCommand("Select * from Users where Username = @uc and Password = @pass");
            comm.Parameters.AddWithValue("@uc", username);
            comm.Parameters.AddWithValue("@pass", password);
            return CreateFromCommand(comm);
        }
        public Task<IEnumerable<User>> GetAllAsync()
        {
            throw new NotImplementedException();
        }
        public Task<IEnumerable<string>> GetUserNamesAsync()
        {
            return Task.Run(() =>
            {
                List<string> x = new List<string>();
                using (SqlConnection conn = new SqlConnection(db.ConnectionString))
                {
                    conn.Open();
                    SqlCommand comm = new SqlCommand("Select Username from Users", conn);
                    var reader = comm.ExecuteReader();
                    while (reader.Read()) x.Add(reader.GetString("Username"));
                    return x.AsEnumerable();
                }
            });
        }


        private User CreateFromCommand(SqlCommand comm)
        {
            using (SqlConnection conn = new SqlConnection(db.ConnectionString))
            {
                conn.Open();
                comm.Connection = conn;
                var reader = comm.ExecuteReader();
                if (!reader.Read()) return null;
                var user = new User()
                {
                    Barcode = reader.GetString("Barcode"),
                    Fullname = reader.GetString("FullName"),
                    ID = Convert.ToInt32(reader["ID"]),
                    IsAdministrator = reader.GetBooleanOrNull("IsAdministrator") ?? false,
                    MagneticID = reader.GetString("Barcode"),
                    Username = reader.GetString("Username"),
                };
                reader.Close();

                SqlCommand cmdPerm = new SqlCommand("Select * from UserPermissions where UserID = @id", conn);
                cmdPerm.Parameters.AddWithValue("@id", user.ID);

                var r = cmdPerm.ExecuteReader();
                List<UserPermission> list = new List<UserPermission>();
                while (r.Read())
                {
                    list.Add(new UserPermission()
                    {
                        CanAcceptDiscountCard = r.GetBooleanOrNull("CanAcceptDiscountCard") ?? true,
                        CanApplyManualDiscount = r.GetBooleanOrNull("CanApplyManualDiscount") ?? false,
                        CanCancel = r.GetBooleanOrNull("CanCancel") ?? false,
                        CanChangePrice = r.GetBooleanOrNull("CanChangePrice") ?? false,
                        CanCreate = r.GetBooleanOrNull("CanCreate") ?? true,
                        CanDecreaseQuantity = r.GetBooleanOrNull("CanDecreaseQuantity") ?? false,
                        CanGiftRow = r.GetBooleanOrNull("CanGiftRow") ?? false,
                        CanSuspend = r.GetBooleanOrNull("CanSuspend") ?? false,
                        CanAddWeightProduct = r.GetBooleanOrNull("CanAddWeightProduct") ?? false,
                        CanAddCountProduct = r.GetBooleanOrNull("CanAddCountProduct") ?? false,
                        Invoice = (InvoiceTypes)Convert.ToInt32(r["Invoice"])
                    });
                }
                user.Permissions = list;
                return user;
            }
        }

        
    }
}
