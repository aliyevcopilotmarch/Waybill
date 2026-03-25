using CashExpert.Core.Domain.Entities;
using CashExpert.WindowsUI.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CashExpert.WindowsUI.Tax
{
    public  class DProgHelper:BaseOperations
    {
        static string filepath = GeneralSettings.Get().DProgLocation + "\\DProg.txt";

        public async void Sale(Invoice invoice)
        {
            decimal cashless = invoice.CashlessPaidedAmount ?? 0;
            decimal cash = invoice.Result.FinalAmount - cashless;
            string username = invoice.User.Username;
            if (GeneralSettings.Get().AskOnlyFiscal)
            {
                WriteOnlyFiscalSale(cashless, invoice);
            }
            else
            {
                WriteSale(cash, cashless, invoice);
            }
        }
        private static void WriteSale(decimal cash, decimal cashless,Invoice invoice)
        {
            if (cashless > 0)
            {
               // WriteBank(cashless);
                //if (cashless < invoice.Result.FinalAmount)
                //{
                //    WriteCash(cash);
                //}
            }
            else
                WriteCash(cash);
        }
        private static void WriteOnlyFiscalSale(decimal cashless,Invoice invoice)
        {
            if (cashless > 0)
            {
                WriteBankAll(invoice);
            }
            else
            {
                WriteCashAll(invoice);
            }
        }

        public  static async void WriteCash(decimal cashSum)
        {

            try
            {
                if (!File.Exists(filepath))
                {
                    using (StreamWriter sw = File.CreateText(filepath))
                    {
                        sw.WriteLine($"E,1,_____,_,__;;{cashSum.ToDecimalString()};1;1;1;0;0;0;");
                        sw.WriteLine("T,1,______,_,__; ;");
                        sw.WriteLine();

                    }
                }
                else
                {
                    using (StreamWriter sw = File.AppendText(filepath))
                    {
                        sw.WriteLine($"E,1,_____,_,__;;{cashSum.ToDecimalString()};1;1;1;0;0;0;");
                        sw.WriteLine("T,1,______,_,__; ;");
                        sw.WriteLine();
                    }
                }
            }
            catch (Exception e)
            {

            }
        }
        public  static async void WriteCashAll(Invoice invoice)
        {

            try
            {
                if (!File.Exists(filepath))
                {
                    using (StreamWriter sw = File.CreateText(filepath))
                    {
                        foreach (var item in invoice.Details)
                        {
                            sw.WriteLine($"E,1,_____,_,__;{item.Product.Name};{item.Amount.ToDecimalString()};1;1;1;0;0;0;");
                        }
                        sw.WriteLine("T,1,______,_,__; ;");
                        sw.WriteLine();

                    }
                }
                else
                {
                    using (StreamWriter sw = File.AppendText(filepath))
                    {
                        foreach (var item in invoice.Details)
                        {
                            sw.WriteLine($"E,1,_____,_,__;{item.Product.Name};{item.Amount.ToDecimalString()};1;1;1;0;0;0;");
                        }
                        sw.WriteLine("T,1,______,_,__; ;");
                        sw.WriteLine();
                    }
                }
            }
            catch (Exception e)
            {

            }
        }
        public static  async void WriteBank(decimal bankSum)
        {
            try
            {

                if (!File.Exists(filepath))
                {
                    using (StreamWriter sw = File.CreateText(filepath))
                    {


                        sw.WriteLine($"E,1,_____,_,__;;{bankSum.ToDecimalString()};1;1;1;0;0;0;");
                        sw.WriteLine("T,N,1,______,_,__; ;");
                        sw.WriteLine();

                    }
                }
                else
                {
                    using (StreamWriter sw = File.AppendText(filepath))
                    {
                        sw.WriteLine($"E,1,_____,_,__;;{bankSum.ToDecimalString()};1;1;1;0;0;0;");
                        sw.WriteLine("T,N,1,______,_,__; ;");
                        sw.WriteLine();
                    }
                }
            }
            catch
            {

            }

        }
        public static async void WriteBankAll(Invoice invoice)
        {
            try
            {

                if (!File.Exists(filepath))
                {
                    using (StreamWriter sw = File.CreateText(filepath))
                    {
                        foreach (var item in invoice.Details)
                        {
                            sw.WriteLine($"E,1,_____,_,__;{item.Product.Name};{item.Amount.ToDecimalString()};1;1;1;0;0;0;");
                        }
                        sw.WriteLine("T,N,1,______,_,__; ;");
                        sw.WriteLine();
                    }
                }
                else
                {
                    using (StreamWriter sw = File.AppendText(filepath))
                    {
                        foreach (var item in invoice.Details)
                        {
                            sw.WriteLine($"E,1,_____,_,__;{item.Product.Name};{item.Amount.ToDecimalString()};1;1;1;0;0;0;");
                        }
                        sw.WriteLine("T,N,1,______,_,__; ;");
                        sw.WriteLine();
                    }
                }
            }
            catch
            {

            }

        }

        public void ZReport()
        {
        }

        public void Return(Invoice invoice)
        {
        }

        public void InitShift()
        {
        }
    }
}
