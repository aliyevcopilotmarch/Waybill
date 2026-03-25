using CashExpert.Core.Domain.Abstract;
using CashExpert.Core.Domain.Entities;
using System;
using System.Data.SqlClient;
using System.Linq;

namespace CashExpert.Core.DataAccess.SqlServer
{
    //Created by Tamerlan Rustambeyli, 5/7/2018 3:38:08 PM
    public class SqlSettingsRepository : ISettingsRepository
    {
        SqlContext db;
        public SqlSettingsRepository(SqlContext db)
        {
            this.db = db;
        }

        public Settings GetSettings()
        {
            using(SqlConnection conn = new SqlConnection(db.ConnectionString))
            {
                conn.Open();
                SqlCommand comm = new SqlCommand("Select TOP(1) * from Settings", conn);
                var r = comm.ExecuteReader();
                if (r.Read())
                {
                    string a = r.GetString("CountGoodPrefixes") ?? "";
                    string b = r.GetString("WeightGoodPrefixes") ?? "";

                    Settings s = new Settings
                    {
                        BonusCoefficient = r.GetDecimalOrNull("BonusCoefficient") ?? 0,
                        CountGoodPrefixes = a.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToArray(),
                        WeightGoodPrefixes = b.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToArray(),
                        IntegralBonus = r.GetBooleanOrNull("IntegralBonus") ?? false
                    };
                    r.Close();
                    return s;
                }
                else return new Settings();
            }
        }
    }
}
