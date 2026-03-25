using CashExpert.Core.Domain.Entities;
using CashExpert.Core.Log;
using CashExpert.Core.Services;
using CashExpert.WindowsUI.Configuration;
using System;
using System.Globalization;

namespace CashExpert.WindowsUI.Tax
{
    public class FPHelper : BaseOperations
    {
        private static string serverAddress = GeneralSettings.Get().ServerAddress;
        FP fp;
        string[] r;
        public FPHelper()
        {
            fp = new FP() { ServerAddress = serverAddress };
        }

        public void Return(Invoice invoice)
        {
            ExpertLogger.WriteLogAsync(this, ExpertLogType.INFO, "Return Started");

            try
            {
                fp.OpenReceiptOrStorno(1, "0", OptionReceiptType.Storno, OptionPrintType.Step_by_step_printing);
                ExpertLogger.WriteLogAsync(this, ExpertLogType.INFO, "OpenReceiptOrStorno");
                fp.SellPLUwithSpecifiedVAT("Invoice", OptionVATClass.VAT_Class_A, (invoice.PaidedAmount.HasValue ? invoice.PaidedAmount.Value : 0), 1, null, null);
                ExpertLogger.WriteLogAsync(this, ExpertLogType.INFO, "SellPLUwithSpecifiedVAT");
                fp.CashPayCloseReceipt();
                ExpertLogger.WriteLogAsync(this, ExpertLogType.INFO, "CloseReceipt");

                //CashPayClose(invoice);
                //CloseFiscalReciept(invoice);
            }
            catch (SException sx)
            {
                HandleException(sx);
            }

            ExpertLogger.WriteLogAsync(this, ExpertLogType.INFO, "Return Finalized");
        }

        public void Sale(Invoice invoice)
        {
            ExpertLogger.WriteLogAsync(this, ExpertLogType.INFO, "Sale Started");

            try
            {   //11
                decimal cashless = invoice.CashlessPaidedAmount ?? 0;
                decimal cash = invoice.Result.FinalAmount - cashless;

                var noTaxCash = invoice.Details.GetAmountWithoutTax();

                cash = cash - noTaxCash;

                if (cash>0)
                {
                    fp.OpenReceiptOrStorno(1, "0", OptionReceiptType.Sale, OptionPrintType.Step_by_step_printing);
                    ExpertLogger.WriteLogAsync(this, ExpertLogType.INFO, "OpenReceiptOrStorno");
                    fp.SellPLUwithSpecifiedVAT("Invoice", OptionVATClass.VAT_Class_A, cash, 1, null, null);
                    ExpertLogger.WriteLogAsync(this, ExpertLogType.INFO, "SellPLUwithSpecifiedVAT");
                    fp.Subtotal(OptionPrinting.Yes, OptionDisplay.No, 0, 0);
                    ExpertLogger.WriteLogAsync(this, ExpertLogType.INFO, "Subtotal");
                    fp.CashPayCloseReceipt();
                }

                ExpertLogger.WriteLogAsync(this, ExpertLogType.INFO, "CloseReceipt");

                //CashPayClose(invoice);
                //CloseFiscalReciept(invoice);
            }
            catch (SException sx)
            {
                HandleException(sx);
            }

            ExpertLogger.WriteLogAsync(this, ExpertLogType.INFO, "Sale Finalized");
        }

        public void CloseFiscalReciept(Invoice ınvoice)
        {
            ExpertLogger.WriteLogAsync(this, ExpertLogType.INFO, "CloseFiscalReciept Started");
            try
            {
                fp.CloseReceipt();
            }
            catch (SException sx)
            {
                HandleException(sx);
            }
            ExpertLogger.WriteLogAsync(this, ExpertLogType.INFO, "CloseFiscalReciept Finalized");
        }


        public void CashPayClose(Invoice ınvoice)
        {
            ExpertLogger.WriteLogAsync(this, ExpertLogType.INFO, "CloseFiscalReciept Started");

            try
            {
                fp.CashPayCloseReceipt();
            }
            catch (SException sx)
            {
                HandleException(sx);
            }
            ExpertLogger.WriteLogAsync(this, ExpertLogType.INFO, "CloseFiscalReciept Finalized");
        }

        public void Subtotal(Invoice ınvoice)
        {
            ExpertLogger.WriteLogAsync(this, ExpertLogType.INFO, "Subtotal Started");

            try
            {
                fp.Subtotal(OptionPrinting.Yes, OptionDisplay.No, 0, 0);
            }
            catch (SException sx)
            {
                HandleException(sx);
            }

            ExpertLogger.WriteLogAsync(this, ExpertLogType.INFO, "Subtotal Finalized");
        }

        public void OpenFiscalReciept(Invoice invoice)
        {
            ExpertLogger.WriteLogAsync(this, ExpertLogType.INFO, "OpenFiscalReciept Started");

            try
            {
                fp.OpenReceiptOrStorno(1, "12345", OptionReceiptType.Sale, OptionPrintType.Step_by_step_printing);
            }
            catch (SException sx)
            {
                HandleException(sx);
            }
            ExpertLogger.WriteLogAsync(this, ExpertLogType.INFO, "OpenFiscalReciept Finalized");

        }

        private decimal parseDecimal(string val)
        {
            decimal dec = 0;
            return tryParseDec(val, out dec) ? dec : 0;
        }
        private static bool tryParseDec(string s, out decimal dec)
        {
            return decimal.TryParse(s.Replace(",", "."), NumberStyles.Any, new CultureInfo("en-US"), out dec);
        }

        public void ZReport()
        {
            Logger.WriteTextAsync("ZReport Started");

            try
            {
                fp.PrintDailyReport(OptionZeroing.Zeroing);
            }
            catch (SException sx)
            {
                HandleException(sx);
            }
            Logger.WriteTextAsync("ZReport Finalized");

        }

        public void XReport()
        {
            Logger.WriteTextAsync("XReport Started");

            try
            {
                fp.PrintDailyReport(OptionZeroing.Without_zeroing);
            }
            catch (SException sx)
            {
                HandleException(sx);
            }
            Logger.WriteTextAsync("XReport Finalized");

        }

        private void HandleException(Exception x)
        {
            if (x is SException)
            {
                var sx = (SException)x;

                // Here are most iportant cases of errors
                switch (sx.ErrType)
                {
                    case SErrorType.ServerDefsMismatch:
                        // The current library version and server definitions version do not match
                        ExpertLogger.WriteLogAsync(this, ExpertLogType.INFO, sx.ToString()); break;
                    case SErrorType.ServMismatchBetweenDefinitionAndFPResult:
                        // The current library version and the fiscal device firmware is not matching
                        ExpertLogger.WriteLogAsync(this, ExpertLogType.INFO, sx.ToString()); break;

                    case SErrorType.ServerAddressNotSet:
                        // Specify server ServerAddress property 
                        ExpertLogger.WriteLogAsync(this, ExpertLogType.INFO, sx.ToString()); break;

                    case SErrorType.ServerConnectionError:
                        // Connection from this app to the server is not established
                        ExpertLogger.WriteLogAsync(this, ExpertLogType.INFO, sx.ToString()); break;

                    case SErrorType.ServSockConnectionFailed:
                        // When the server can not connect to the fiscal device
                        ExpertLogger.WriteLogAsync(this, ExpertLogType.INFO, sx.ToString()); break;

                    case SErrorType.ServTCPAuth:
                        // Wrong device ТCP password
                        ExpertLogger.WriteLogAsync(this, ExpertLogType.INFO, sx.ToString()); break;

                    case SErrorType.ServWaitOtherClientCmdProcessingTimeOut:
                        // Proccessing of other clients command is taking too long
                        ExpertLogger.WriteLogAsync(this, ExpertLogType.INFO, sx.ToString()); break;


                    case SErrorType.FPException:
                        // Fiscal device is angry about your last command :)
                        /**
                        Posible reasons:  
                 sx.STE1 =                                              sx.STE2 =
                         30 OK                                                   30 OK                                 
                         31 Out of paper, printer failure                        31 Invalid command
                         32 Registers overflow                                   32 Illegal command
                         33 Clock failure or incorrect date&time                 33 Z daily report is not zero
                         34 Opened fiscal receipt                                34 Syntax error
                         35 Payment residue account                              35 Input registers overflow
                         36 Opened non-fiscal receipt                            36 Zero input registers
                         37 Registered payment but receipt is not closed         37 Unavailable transaction for correction
                         38 Fiscal memory failure                                38 Insufficient amount on hand
                         39 Incorrect password                                   3A No access
                         3a Missing external display
                         3b 24hours block – missing Z report
                         3c Overheated printer thermal head.
                         3d Interrupt power supply in fiscal receipt (one time until status is read)
                         3e Overflow EJ
                         3f Insufficient conditions
                      **/

                        if (sx.STE1 == 0x30 && sx.STE2 == 0x32)
                        {
                            //sx.STE1 == 0x30 - command is OK  AND  sx.STE2 == 0x32 - command is Illegal in current context    
                        }

                        if (sx.STE1 == 0x30 && sx.STE2 == 0x33)
                        {
                            //sx.STE1 == 0x30 - command is OK  AND sx.STE2 == 0x33 - make Z report
                        }

                        if (sx.STE1 == 0x34 && sx.STE2 == 0x32)
                        {
                            //sx.STE1 == 0x34 - Opened fiscal receipt  AND  sx.STE2 == 0x32 - command is Illegal in current context
                        }
                        ExpertLogger.WriteLogAsync(this, ExpertLogType.INFO, sx.ToString()); break;

                    default: ExpertLogger.WriteLogAsync(this, ExpertLogType.INFO, sx.ToString()); break;
                }
            }
            else
            {
                ExpertLogger.WriteLogAsync(this, ExpertLogType.INFO, x.Message);

                throw new Exception(x.Message);
            }
        }

        public void InitShift()
        {
            ExpertLogger.WriteLogAsync(this, ExpertLogType.INFO, "InitShift Started");

            try
            {
                string comPort = "";
                int baud = 0;

                if (fp.ServerFindDevice(out comPort, out baud))
                {
                   var Device = new Device()
                    {
                        COMPort = comPort,
                        BaudRate = Convert.ToInt32(baud),
                    };

                    fp.ServerCloseDeviceConnection();
                    fp.ServerSetDeviceSerialPortSettings(Device.COMPort, Device.BaudRate);

                }
            }
            catch (SException sx)
            {
                HandleException(sx);
            }

            ExpertLogger.WriteLogAsync(this, ExpertLogType.INFO, "InitShift Finalized");

        }

        public class Device
        {
            public int BaudRate { get; set; }
            public string COMPort { get; set; }
            public string DevName { get; set; }
            public int Port { get; set; }
            public string Password { get; set; }



        }
    }
}
