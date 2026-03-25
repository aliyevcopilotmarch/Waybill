using CashExpert.CommonUI.Forms;
using CashExpert.RemoteViewer.Models;
using System;
using System.Data.SqlClient;

namespace CashExpert.RemoteViewer.Forms
{
    public partial class FormCancelExportation : FormTool
    {
        CashServer server;
        public FormCancelExportation(CashServer server, object d1, object d2)
        {
            InitializeComponent();

            this.server = server;
            lblCashMachineId.Text = $"{server.MachineName} ({server.ServerAddress})";
            dt1.EditValue = d1;
            dt2.EditValue = d2;
        }

        private void SaveClose(object sender, EventArgs e)
        {
            if (dt1.EditValue == null)
            {
                dt1.ErrorText = "Tarix seçin";
                return;
            }
            if (dt2.EditValue == null)
            {
                dt2.ErrorText = "Tarix seçin";
                return;
            }

            if (dt1.DateTime >= dt2.DateTime)
            {
                Warning("Birinci tarix ikinci tarixdən böyük ola bilməz");
                return;
            }
            try
            {
                using (SqlConnection conn = new SqlConnection(server.GetConnectionString()))
                {
                    Wait();
                    conn.Open();
                    SqlCommand comm = new SqlCommand("Select COUNT(ID) from Invoices where CreationDate >= @dt1 and CreationDate <= @dt2", conn);
                    comm.Parameters.AddWithValue("@dt1", dt1.DateTime);
                    comm.Parameters.AddWithValue("@dt2", dt2.DateTime);
                    int count = (int)comm.ExecuteScalar();
                    Default();
                    var rs = Question($"{count} sayda sənədin eksportu ləğv olunacaqdır, davam edilsin?!");
                    if (rs != System.Windows.Forms.DialogResult.Yes) return;
                    Wait();
                    comm.CommandText = "Update Invoices set Exported = 0 where CreationDate >= @dt1 and CreationDate <= @dt2";
                    comm.ExecuteNonQuery();
                    Default();
                    Close();
                    DialogResult = System.Windows.Forms.DialogResult.OK;
                }
            }
            catch(Exception ex)
            {
                Warning(ex.Message, "XƏTA");
            }
        }
    }
}
