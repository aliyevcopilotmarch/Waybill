using CashExpert.Core.Domain.Entities;
using CashExpert.WindowsUI.Commands.InvoiceCommand;
using CashExpert.WindowsUI.Forms;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace CashExpert.WindowsUI.HelpersAndExtensions
{
    //Created by Tamerlan Rustambeyli, 5/22/2018 6:43:52 PM
    public class InvoiceHelper
    {
        private const string TempFileName = "LastInvoice.json";

        public static void SaveToTemporary(Invoice inv)
        {
            if (inv.Details.Count <= 0) return;
            Task.Run(() =>
            {
                try
                {
                    string json = inv.SerializeToJson();
                    File.WriteAllText(TempFileName, json);
                }
                catch(Exception ex)
                { }
            });
        }
        public static void ClearTemp()
        {
            try
            {
                File.Delete(TempFileName);
            }
            catch { }
        }

        public static void CheckExists(IInvoiceCreationListener listener)
        {
            try
            {
                if (!File.Exists(TempFileName)) return;
                string json = File.ReadAllText(TempFileName);
                if (json.IsEmpty()) return;


                var obj = JsonConvert.DeserializeObject<dynamic>(json);
                if (obj == null) return;
                var type = (InvoiceTypes)obj.Type;
                Invoice temp = null;
                Invoice inv = null;

                switch (type)
                {
                    case InvoiceTypes.Selling: temp = json.DeserializeAsJson<Selling>(); inv = new Selling(); break;
                    case InvoiceTypes.Return: temp = json.DeserializeAsJson<Return>(); inv = new Return(); break;
                }
                if (temp == null) return;

                inv.Cancelled = temp.Cancelled;
                inv.CashMachineID = temp.CashMachineID;
                inv.Configuration = temp.Configuration;
                inv.CreationDate = temp.CreationDate;
                inv.Customer = temp.Customer;
                inv.DiscountForAmount = temp.DiscountForAmount;
                inv.Exported = temp.Exported;
                inv.ManualDiscountPercent = temp.ManualDiscountPercent;
                inv.ID = temp.ID;
                inv.PaidedAmount = temp.PaidedAmount;
                inv.CashlessPaidedAmount = temp.CashlessPaidedAmount;
                inv.PrintCount = temp.PrintCount;
                inv.ReportConfig = temp.ReportConfig;
                inv.Suspended = temp.Suspended;
                inv.TicketCaption = temp.TicketCaption;
                inv.User = Program.CurrentUser;

                foreach (var x in temp.Details)
                {
                    InvoiceDetail det = InvoiceDetail.Create(inv, x.Product);
                    det.ID = x.ID;
                    det.IsDeleted = x.IsDeleted;
                    det.IsGift = x.IsGift;
                    det.Quantity = x.Quantity;
                    det.ScanDate = x.ScanDate;
                    inv.Details.Add(det);
                }
                using (FormRecoverUnexpectedShutdown frm = new FormRecoverUnexpectedShutdown(inv))
                    frm.ShowDialog();

                listener.SetInvoice(inv);

            }
            catch (Exception ex)
            {
            }
        }
    }
}



