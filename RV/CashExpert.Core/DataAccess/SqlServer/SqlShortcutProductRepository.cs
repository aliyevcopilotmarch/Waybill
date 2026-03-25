using CashExpert.Core.Domain.Abstract;
using CashExpert.Core.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace CashExpert.Core.DataAccess.SqlServer
{
    //Created by Tamerlan Rustambeyli, 5/14/2018 3:03:15 PM
    public class SqlShortcutProductRepository : IShortcutProductRepository
    {
        SqlContext db;
        public SqlShortcutProductRepository(SqlContext db)
        {
            this.db = db;
        }

        public ShortcutGroup FindById(object id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<ShortcutGroup> GetAll()
        {
            using (SqlConnection conn = new SqlConnection(db.ConnectionString))
            {
                List<ShortcutGroup> list = new List<ShortcutGroup>();
                int last = -1;

                SqlCommand cmd = new SqlCommand("select *, P.Name ProductName from ShortcutGroups G LEFT JOIN ShortcutItems I ON G.ID = I.GroupID LEFT JOIN Products P ON P.Barcode = I.Barcode order by G.DisplayOrder", conn);
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int id = reader.GetInt32("ID");
                    if (id != last)
                    {
                        list.Add(new ShortcutGroup
                        {
                            ID = id,
                            Name = reader.GetString("Name"),
                            Items = new List<ShortcutItem>()
                        });
                        last = id;
                    }
                    var gr = list.Last();
                    gr.Items.Add(new ShortcutItem(gr)
                    {
                        ProductName = reader.GetString("ProductName"),
                        Barcode = reader.GetString("Barcode"),
                        KeyChar = Convert.ToChar(reader.GetString("KeyChar")[0])
                    });
                }

                return list;
            }
        }

        public Task<IEnumerable<ShortcutGroup>> GetAllAsync()
        {
            return Task.Run(()=> { return GetAll(); });
        }

    }
}
