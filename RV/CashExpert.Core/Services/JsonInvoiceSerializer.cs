using CashExpert.Core.Domain.Entities;
using Newtonsoft.Json;
using System;
using System.IO;

namespace CashExpert.Core.Services
{
    //Created by Tamerlan Rustambeyli, 5/16/2018 2:55:55 PM
    public class JsonInvoiceSerializer : IInvoiceSerializer
    {
        public async void Serialize(Invoice inv)
        {
            try
            {
                JsonConvert.DefaultSettings = () => new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore, Formatting = Formatting.Indented };
                var json = JsonConvert.SerializeObject(inv);
                Directory.CreateDirectory("Recovered/");
                File.WriteAllText("Recovered/" + inv.Barcode + ".json", json);
          
            }
            catch (Exception ex)
            {
            }
        }
    }
}
