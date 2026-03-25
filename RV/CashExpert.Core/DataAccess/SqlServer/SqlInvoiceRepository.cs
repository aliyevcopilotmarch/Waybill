using CashExpert.Core.Domain.Abstract;
using CashExpert.Core.Domain.Entities;
using CashExpert.Core.Factory;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace CashExpert.Core.DataAccess.SqlServer
{
    //Created by Tamerlan Rustambeyli, 5/7/2018 4:02:04 PM
    public class SqlInvoiceRepository : IInvoiceRepository
    {
        SqlContext db;
        public SqlInvoiceRepository(SqlContext db)
        {
            this.db = db;
        }

        public Invoice FindById(object id)
        {
            SqlCommand cmd = new SqlCommand($"Select * from Invoices where ID = @id");
            cmd.Parameters.AddWithValue("@id", id);
            return GetInvoice(cmd);
        }
        public Task<Invoice> FindByIdAsync(int id)
        {
            return Task.Run(() => { return FindById(id); });
        }
        public Invoice FindByBarcode(string barcode)
        {
            SqlCommand cmd = new SqlCommand($"Select * from Invoices where Barcode = @id");
            cmd.Parameters.AddWithValue("@id", barcode);
            return GetInvoice(cmd);
        }
        public Invoice GetLastInvoice(int userId)
        {
            SqlCommand cmd = new SqlCommand($"Select TOP(1) * from Invoices where UserID = @id order by ID desc");
            cmd.Parameters.AddWithValue("@id", userId);
            return GetInvoice(cmd);
        }
        public int GetAllInvoicesCount()
        {
            using (SqlConnection cnn = new SqlConnection(db.ConnectionString))
            {
                cnn.Open();
                return (int)new SqlCommand("Select COUNT(*) from Invoices", cnn).ExecuteScalar();
            }
        }

        public void DeleteAllInvoices()
        {
            using (SqlConnection cnn = new SqlConnection(db.ConnectionString))
            {
                cnn.Open();
                new SqlCommand("Delete from InvoiceDetails", cnn).ExecuteNonQuery();
                new SqlCommand("Delete from Invoices", cnn).ExecuteNonQuery();
            }
        }

        public Task<IEnumerable<Invoice>> GetAllAsync()
        {
            throw new NotSupportedException("Getting all invoices at once is not supported");
        }
        public Task<IEnumerable<Invoice>> GetSuspendedInvoicesAsync(int userId)
        {
            return Task.Run(() =>
            {
                using (SqlConnection conn = new SqlConnection(db.ConnectionString))
                {
                    List<Invoice> invs = new List<Invoice>();
                    conn.Open();
                    SqlCommand comm = new SqlCommand("Select TOP(50) ID from Invoices where Suspended = 1 and UserID = @user", conn);
                    comm.Parameters.AddWithValue("@user", userId);
                    var reader = comm.ExecuteReader();
                    while (reader.Read())
                        invs.Add(GetInvoice(new SqlCommand("Select * from Invoices where ID = " + reader.GetInt32("ID"))));
                    return invs.AsEnumerable();
                }
            });
        }
        public Task<SessionReport> GetSessionReportAsync(int userId)
        {
            return Task.Run(() =>
            {
                using (SqlConnection conn = new SqlConnection(db.ConnectionString))
                {
                    SqlCommand comm = new SqlCommand("Exec PGetSessionReport @user", conn);
                    comm.Parameters.AddWithValue("@user", userId);
                    conn.Open();
                    var reader = comm.ExecuteReader();
                    if (reader.Read())
                        return new SessionReport
                        {
                            CancelledCount = reader.GetInt32OrNull("CancelledCount") ?? 0,
                            CancelledSum = reader.GetDecimalOrNull("CancelledSum") ?? 0,

                            ReturnCount = reader.GetInt32OrNull("ReturnCount") ?? 0,
                            ReturnSum = reader.GetDecimalOrNull("ReturnSum") ?? 0,

                            SellingCount = reader.GetInt32OrNull("SellingCount") ?? 0,
                            SellingSum = reader.GetDecimalOrNull("SellingSum") ?? 0,

                            BankSellingSum = reader.GetDecimalOrNull("BankPaymentSum") ?? 0,

                            DeletedRowCount = reader.GetInt32OrNull("DeletedRowCount") ?? 0
                        };
                    return null;
                }
            });
        }
        public Task<int> GetSuspendedInvoicesCountAsync(int user)
        {
            return Task.Run(() =>
            {
                return GetSuspendedInvoicesCount(user);
            });
        }
        public int GetSuspendedInvoicesCount(int user)
        {
            using (SqlConnection conn = new SqlConnection(db.ConnectionString))
            {
                conn.Open();
                SqlCommand comm = new SqlCommand("Select COUNT(ID) from Invoices where Suspended = 1 and UserID = " + user, conn);

                return (int)comm.ExecuteScalar();
            }
        }

        public void Add(Invoice x)
        {
            //Delete if existing
            using (SqlConnection conn = new SqlConnection(db.ConnectionString))
            {
                conn.Open();
                var tr = conn.BeginTransaction();

                SqlCommand cmdRemove = new SqlCommand("Delete from Invoices where Suspended = 1 AND ID = " + x.ID, conn);
                cmdRemove.Transaction = tr;
                cmdRemove.ExecuteNonQuery();

                SqlCommand cmdInv = new SqlCommand();
                cmdInv.Connection = conn;
                cmdInv.Transaction = tr;
                cmdInv.CommandText = @"Insert into Invoices
            (CreationDate, [Type], UserFullName, UserID, Cancelled, Suspended, AmountWithoutDiscount, FinalAmount, ManualDiscountPercent, DiscountForAmount, CustomerDiscount, CustomerID, PaidedAmount, CashlessPaidedAmount, Exported, Barcode, PrintCount, CustomerInitialBonus, CustomerBonus, CustomerName, CashMachineID, TicketCaption, UserSerializedJson, CustomerSerializedJson, ConfigurationSerializedJson, ReportConfigSerializedJson) output INSERTED.ID VALUES 
            (@CreationDate, @Type, @UserFullName, @UserID, @Cancelled, @Suspended, @AmountWithoutDiscount, @FinalAmount, @ManualDiscountPercent, @DiscountForAmount, @CustomerDiscount, @CustomerID, @PaidedAmount, @CashlessPaidedAmount, @Exported, @Barcode, @PrintCount, @CustomerInitialBonus, @CustomerBonus, @CustomerName, @CashMachineID, @TicketCaption, @UserSerializedJson, @CustomerSerializedJson, @ConfigurationSerializedJson, @ReportConfigSerializedJson);";

                var rs = x.Result;
                cmdInv.Parameters.AddWithValue("@CreationDate", x.CreationDate);
                cmdInv.Parameters.AddWithValue("@Type", x.Type);
                cmdInv.Parameters.AddWithValue("@UserFullName", x.User.Fullname);
                cmdInv.Parameters.AddWithValue("@UserID", x.User.ID);
                cmdInv.Parameters.AddWithValue("@Cancelled", x.Cancelled);
                cmdInv.Parameters.AddWithValue("@Suspended", x.Suspended);
                cmdInv.Parameters.AddWithValue("@AmountWithoutDiscount", rs.AmountWithoutDiscount);
                cmdInv.Parameters.AddWithValue("@FinalAmount", rs.FinalAmount);
                cmdInv.Parameters.AddWithValue("@ManualDiscountPercent", x.ManualDiscountPercent);
                cmdInv.Parameters.AddWithValue("@DiscountForAmount", x.DiscountForAmount);
                cmdInv.Parameters.AddWithValue("@CustomerDiscount", x.Customer == null ? (object)DBNull.Value : x.Customer.DiscountPercent);
                cmdInv.Parameters.AddWithValue("@CustomerName", x.Customer == null ? (object)DBNull.Value : x.Customer.FullName);
                cmdInv.Parameters.AddWithValue("@CustomerID", x.Customer == null ? (object)DBNull.Value : x.Customer.ID);
                cmdInv.Parameters.AddWithValue("@PaidedAmount", x.PaidedAmount ?? (object)DBNull.Value);
                cmdInv.Parameters.AddWithValue("@CashlessPaidedAmount", x.CashlessPaidedAmount ?? (object)DBNull.Value);
                cmdInv.Parameters.AddWithValue("@Exported", x.Exported);
                cmdInv.Parameters.AddWithValue("@Barcode", x.Barcode);
                cmdInv.Parameters.AddWithValue("@PrintCount", x.PrintCount);
                cmdInv.Parameters.AddWithValue("@CustomerInitialBonus", x.Customer == null ? (object)DBNull.Value : x.Customer.InitialBonusScore);
                cmdInv.Parameters.AddWithValue("@CustomerBonus", x.CustomerBonus ?? (object)DBNull.Value);
                cmdInv.Parameters.AddWithValue("@CashMachineID", x.CashMachineID);
                cmdInv.Parameters.AddWithValue("@TicketCaption", x.TicketCaption ?? (object)DBNull.Value);
                cmdInv.Parameters.AddWithValue("@UserSerializedJson", x.User.SerializeToJson());
                cmdInv.Parameters.AddWithValue("@CustomerSerializedJson", x.Customer == null ? (object)DBNull.Value : x.Customer.SerializeToJson());
                cmdInv.Parameters.AddWithValue("@ConfigurationSerializedJson", x.Configuration.SerializeToJson());
                cmdInv.Parameters.AddWithValue("@ReportConfigSerializedJson", x.ReportConfig.SerializeToJson());

                x.ID = (int)cmdInv.ExecuteScalar();

                foreach (var det in x.Details)
                {
                    SqlCommand cmdDet = new SqlCommand();
                    cmdDet.CommandText = @"Insert into InvoiceDetails 
                         (InvoiceID, GoodName, Barcode, OriginalPrice, SoldPrice, Quantity, Amount, Deleted, IsGift, ScanDate, TotalDiscountPercent, TotalDiscountAmount, ProductSerializedJson) VALUES
                         (@InvoiceID, @GoodName, @Barcode, @OriginalPrice, @SoldPrice, @Quantity, @Amount, @Deleted, @IsGift, @ScanDate, @TotalDiscountPercent, @TotalDiscountAmount, @ProductSerializedJson)";
                    cmdDet.Connection = conn;
                    cmdDet.Transaction = tr;

                    cmdDet.Parameters.AddWithValue("@InvoiceID", x.ID);
                    cmdDet.Parameters.AddWithValue("@GoodName", det.Product.Name);
                    cmdDet.Parameters.AddWithValue("@Barcode", det.Product.Barcode);
                    cmdDet.Parameters.AddWithValue("@OriginalPrice", det.Product.Price);
                    cmdDet.Parameters.AddWithValue("@SoldPrice", det.SoldPrice);
                    cmdDet.Parameters.AddWithValue("@Quantity", det.Quantity);
                    cmdDet.Parameters.AddWithValue("@Amount", det.Amount);
                    cmdDet.Parameters.AddWithValue("@Deleted", det.IsDeleted);
                    cmdDet.Parameters.AddWithValue("@IsGift", det.IsGift);
                    cmdDet.Parameters.AddWithValue("@ScanDate", det.ScanDate);
                    cmdDet.Parameters.AddWithValue("@TotalDiscountPercent", det.TotalDiscountPercent);
                    cmdDet.Parameters.AddWithValue("@TotalDiscountAmount", det.TotalDiscountAmount);
                    cmdDet.Parameters.AddWithValue("@ProductSerializedJson", det.Product.SerializeToJson());

                    cmdDet.ExecuteNonQuery();
                }

                //Update customer bonus
                var bonus = x.CustomerBonus;
                if (x.Customer != null && bonus.HasValue)
                {
                    SqlCommand cmd = new SqlCommand("Update Customers set InitialBonusScore += @bonus where ID = @id", conn);
                    cmd.Parameters.AddWithValue("@id", x.Customer.ID);
                    cmd.Parameters.AddWithValue("@bonus", bonus.Value);
                    cmd.Transaction = tr;
                }
                tr.Commit();
            }
        }

        private Invoice GetInvoice(SqlCommand cmd)
        {
            using (SqlConnection conn = new SqlConnection(db.ConnectionString))
            {
                cmd.Connection = conn;
                conn.Open();

                var r = cmd.ExecuteReader();
                if (!r.Read()) return null;

                InvoiceTypes type = (InvoiceTypes)Convert.ToInt32(r["Type"]);
                Invoice inv = new StandartInvoiceFactory().CreateFromType(type, db.UnitOfWork);


                inv.ID = r.GetInt32("ID");
                inv.CreationDate = r.GetDateTime("CreationDate");
                inv.User = r.GetString("UserSerializedJson").DeserializeAsJson<User>();
                inv.Cancelled = r.GetBoolean("Cancelled");
                inv.Suspended = r.GetBoolean("Suspended");
                inv.ManualDiscountPercent = r.GetDecimalOrNull("ManualDiscountPercent") ?? 0;
                inv.DiscountForAmount = r.GetDecimalOrNull("DiscountForAmount") ?? 0;
                inv.Customer = r.GetString("CustomerSerializedJson").DeserializeAsJson<Customer>();
                inv.PaidedAmount = r.GetDecimalOrNull("PaidedAmount") ?? 0;
                inv.CashlessPaidedAmount = r.GetDecimalOrNull("CashlessPaidedAmount") ?? 0;
                inv.Exported = r.GetBoolean("Exported");
                inv.PrintCount = r.GetInt32("PrintCount");
                inv.CashMachineID = r.GetInt32("CashMachineID");
                inv.TicketCaption = r.GetString("TicketCaption");
                inv.Configuration = r.GetString("ConfigurationSerializedJson").DeserializeAsJson<InvoiceConfiguration>() ?? new InvoiceConfiguration();
                inv.ReportConfig = r.GetString("ReportConfigSerializedJson").DeserializeAsJson<ReportConfig>();
                r.Close();

                //Populate details
                cmd = new SqlCommand("Select * from InvoiceDetails where InvoiceID = " + inv.ID, conn);
                SqlDataReader rdDetails = cmd.ExecuteReader();
                InvoiceDetailCollection details = new InvoiceDetailCollection(inv);
                while (rdDetails.Read())
                {
                    Product p = rdDetails.GetString("ProductSerializedJson").DeserializeAsJson<Product>();
                    if (p == null) continue;
                    details.Add(new InvoiceDetail(inv, p)
                    {
                        ID = rdDetails.GetInt32("ID"),
                        IsDeleted = rdDetails.GetBoolean("Deleted"),
                        IsGift = rdDetails.GetBoolean("IsGift"),
                        Quantity = rdDetails.GetDecimal("Quantity"),
                        ScanDate = rdDetails.GetDateTime("ScanDate"),
                        TotalDiscountPercent = rdDetails.GetDecimal("TotalDiscountPercent")
                    });
                }
                inv.Details = details;

                return inv;
            }
        }

    }
}
