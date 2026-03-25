using CashExpert.Core.Domain.Entities;
using CashExpert.Core.Log;
using CashExpert.DP25;
using CashExpert.WindowsUI.Configuration;
using CashExpert.WindowsUI.HelpersAndExtensions;
using System;

namespace CashExpert.WindowsUI.Tax
{
    public class DP25Helper : BaseOperations
    {
        private static string com = GeneralSettings.Get().DP25Port.ToLower();
        Datecs datec;
        string[] r;
        public DP25Helper()
        {
            datec = new Datecs();
            r= datec.InitDp25(com);
        }

        public void InitShift()
        {
        }

        public void Return(Invoice invoice)
        {
            try
            {
                decimal cashless = invoice.CashlessPaidedAmount ?? 0;
                decimal cash = invoice.Result.FinalAmount - cashless;

                r = datec.Exec(48, "1", "1", "1", "1");

                r = datec.Exec(49, "Product1", "1", $"{cash}", "1", "", "", "1");

                r = datec.Exec(51, "1", "", "", "");
                r = datec.Exec(53, "", $"{cash}", "1");
                r = datec.Exec(56);

            }
            catch (Exception e)
            {
                ExpertLogger.WriteLogAsync(ExpertLogType.ERROR, e.Message,"Return Catch");
            }

        }

        public async void Sale(Invoice invoice)
        {
            try
            {
               
                decimal cashless = invoice.CashlessPaidedAmount ?? 0;
                decimal cash = invoice.Result.FinalAmount - cashless;

                r = datec.Exec(48, "1", "1", "1", "0");

                if (cash != 0)
                {
                    r = datec.Exec(49, "Product1", "1", $"{cash}", "1", "", "", "1");
                    r = datec.Exec(51, "1", "", "", "");
                    r = datec.Exec(53, "", "");
                    r = datec.Exec(56);

                }
            }

            catch (Exception e)
            {
                ExpertLogger.WriteLogAsync(ExpertLogType.ERROR, e.Message,"Sale Catch");

            }
        }

        public async void ZReport()
        {
            try
            {
                r = datec.Exec(69, "Z");
            }

            catch (Exception e)
            {
                ExpertLogger.WriteLogAsync(ExpertLogType.ERROR, e.ToString(),"Z-Report");
            }
        }
    }
}
