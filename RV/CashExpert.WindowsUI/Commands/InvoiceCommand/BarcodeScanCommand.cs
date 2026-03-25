using CashExpert.Core.Domain.Abstract;
using CashExpert.Core.Domain.Entities;
using CashExpert.WindowsUI.HelpersAndExtensions;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;

namespace CashExpert.WindowsUI.Commands.InvoiceCommand
{
    //Created by Tamerlan Rustambeyli, 5/18/2018 12:11:57 PM
    public class BarcodeScanCommand : InvoiceCommandBase
    {
        IInvoiceCreationListener listener;
        IEnumerable<string> weightPrefixes;
        IEnumerable<string> countPrefixes;
        IUnitOfWork db;
        SoundPlayer player = new SoundPlayer();

        public BarcodeScanCommand(IInvoiceCreationListener listener, IUnitOfWork db)
        {
            this.listener = listener;
            this.db = db;
            this.weightPrefixes = db.Settings.WeightGoodPrefixes;
            this.countPrefixes = db.Settings.CountGoodPrefixes;
        }

        public override bool Execute(Invoice invoice)
        {
            throw new NotImplementedException();
        }
        public bool Execute(Invoice x, string barcode, long completionMilliseconds, GridControl grid)
        {
            try
            {
                if (barcode.Length < 5) return false;

                //if (barcode.ToLower().StartsWith("cx"))
                if (barcode.ToLower().StartsWith("ჩ")) 
                {
                    var inv = db.InvoiceRepository.FindByBarcode(barcode.Replace("ჩ", "CX"));
                    if (inv == null)
                    {
                        //grid.ShowToast("Sənəd tapılmadı\n" + barcode, 5000);
                        grid.ShowToast("დოკუმენტი ვერ მოიძებნა \n" + barcode, 3000);
                        LogHelper.WriteLog(LogTypes.Error, $"{barcode} barkodlu sənəd skan olundu, lakin sənəd tapılmadı.");
                        return false;
                    }
                    listener.SetInvoice(inv, true);
                    return true;
                }
                string pref = barcode.Substring(0, 2);
                Product product;
                decimal q;

                if (weightPrefixes != null && weightPrefixes.Contains(pref))
                {
                    if (completionMilliseconds > Config.SettingsBarcode.BarcodeCompletionTimeout)
                    {
                        LogHelper.WriteLog(LogTypes.Error, $"{barcode} barkodu {completionMilliseconds} milli saniyədə daxil edildi, lakin qəbul olunmadı.");
                        //grid.ShowToast("Barkod qəbul olunmur!", 3000);
                        grid.ShowToast("შტრიხკოდის მიღება არ არის მიღებული \n", 3000);
                        return false;
                    }
                    product = db.ProductRepository.FindByBarcode(ExtractBarcode(barcode));
                    q = ExtractQuantity(barcode) / 1000;
                }
                else if (countPrefixes != null && countPrefixes.Contains(pref))
                {
                    if (completionMilliseconds > Config.SettingsBarcode.BarcodeCompletionTimeout)
                    {
                        LogHelper.WriteLog(LogTypes.Error, $"{barcode} barkodu {completionMilliseconds} milli saniyədə daxil edildi, lakin qəbul olunmadı.");
                        //grid.ShowToast("Barkod qəbul olunmur!", 3000);
                        grid.ShowToast("შტრიხკოდის მიღება არ არის მიღებული \n", 3000);
                        return false;
                    }
                    product = db.ProductRepository.FindByBarcode(ExtractBarcode(barcode));
                    q = ExtractQuantity(barcode);
                }
                else
                {
                    product = db.ProductRepository.FindByBarcode(barcode);
                    q = 1;
                }

                if (product == null)
                {
                    //grid.ShowToast("BARKOD TAPILMADI\n" + barcode, 3000);
                    grid.ShowToast("ბარკოდი  არ მოიპოვა" + barcode, 3000);
                    try { player.SoundLocation = Config.SettingsGeneral.BarcodeNotFoundSound; player.Play(); }
                    catch { }
                    LogHelper.WriteLog(LogTypes.Error, $"{barcode} barkodu skan olundu, lakin barkod tapılmadı!");
                    return false;
                }
                var det = InvoiceDetail.Create(x, product);
                det.Quantity = q;
                x.Details.Add(det);
                return true;
            }
            catch(Exception ex)
            {
                //grid.ShowToast("BARKOD DÜZGÜN DEYİL\n" + barcode, 3000);
                grid.ShowToast("შტრიხკოდი არასწორია" + barcode, 3000);
                LogHelper.WriteLog(LogTypes.Error, $"{barcode} barkodu skan olundu. Əməliyyat səhv ilə nəticələndi. " + ex.Message);
                return false;
            }
        }

        private string ExtractBarcode(string bc)
        {
            return bc.Substring(Config.SettingsBarcode.BarcodeStartIndex, Config.SettingsBarcode.BarcodeLength);
        }

        private decimal ExtractQuantity(string bc)
        {
            return Convert.ToDecimal(bc.Substring(Config.SettingsBarcode.QuantityStartIndex, Config.SettingsBarcode.QuantityLength));
        }
    }
}
