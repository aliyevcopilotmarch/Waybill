using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CashExpert.WindowsUI.Tax
{
    public class FP : FPcore
    {
        public FP()
        {
            VersionDef = 1906171630;
        }

        /// <summary>
        /// Cancel the opened fiscal receipt.
        /// </summary>
        public void CancelReceipt()
        {
            Do("CancelReceipt");
        }

        /// <summary>
        /// Register the payment in the receipt with specified type of payment and exact amount received.
        /// </summary>
        /// <param name="optionPaymentType">1 symbol for payment type: 
        ///  - '0' - Payment 0 
        ///  - '1' - Payment 1 
        ///  - '2' - Payment 2 
        ///  - '3' - Payment 3 
        ///  - '4' - Currency</param>
        public void PayExactSum(OptionPaymentType optionPaymentType)
        {
            Do("PayExactSum", "OptionPaymentType", optionPaymentType);
        }

        /// <summary>
        /// Registers the payment in the receipt with specified type of payment and amount received.
        /// </summary>
        /// <param name="optionPaymentType">1 symbol for payment type: 
        ///  - '0' - Payment 0  
        ///  - '1' - Payment 1  
        ///  - '2' - Payment 2  
        ///  - '3' - Payment 3  
        ///  - '4' - Currency</param>
        /// <param name="optionChange">Default value is 0, 1 symbol with value: 
        ///  - '0 - With Change 
        ///  - '1' - Without Change</param>
        /// <param name="amount">Up to 10 characters for received amount</param>
        /// <param name="optionChangeType">1 symbols with value: 
        ///  - '0' - Change In Cash 
        ///  - '1' - Same As The payment 
        ///  - '2' - Change In Currency</param>
        public void Payment(OptionPaymentType optionPaymentType, OptionChange optionChange, decimal amount, OptionChangeType? optionChangeType)
        {
            Do("Payment", "OptionPaymentType", optionPaymentType, "OptionChange", optionChange, "Amount", amount, "OptionChangeType", optionChangeType);
        }


        /// <summary>
        /// Depending on the parameter prints:   daily fiscal report with zeroing and fiscal memory record, preceded by Electronic Journal report print ('Z');  daily fiscal report without zeroing ('X');
        /// </summary>
        /// <param name="optionZeroing">with following values: 
        ///  - 'Z' -Zeroing 
        ///  - 'X' - Without zeroing</param>
        public void PrintDailyReport(OptionZeroing optionZeroing)
        {
            Do("PrintDailyReport", "OptionZeroing", optionZeroing);
        }

        /// <summary>
        /// Prints a free text.
        /// </summary>
        /// <param name="text">Free text - TextLength symbols</param>
        public void PrintText(string text)
        {
            Do("PrintText", "Text", text);
        }
            
        /// <summary>
        /// Calculate the subtotal amount with printing and display visualization options. Provide information about values of the calculated amounts. If a percent or value discount/addition has been specified the subtotal and the discount/addition value will be printed regardless the parameter for printing.
        /// </summary>
        /// <param name="optionPrinting">1 symbol with value: 
        ///  - '1' - Yes 
        ///  - '0' - No</param>
        /// <param name="optionDisplay">1 symbol with value: 
        ///  - '1' - Yes 
        ///  - '0' - No</param>
        /// <param name="discAddV">Up to 8 symbols for the value of the 
        /// discount/addition. Use minus sign '-' for discount</param>
        /// <param name="discAddP">Up to 7 symbols for the percentage value of the 
        /// discount/addition. Use minus sign '-' for discount</param>
        public decimal Subtotal(OptionPrinting optionPrinting, OptionDisplay optionDisplay, decimal? discAddV, decimal? discAddP)
        {
            return CreateRes<decimal>(Do("Subtotal", "OptionPrinting", optionPrinting, "OptionDisplay", optionDisplay, "DiscAddV", discAddV, "DiscAddP", discAddP));
        }


        /// <summary>
        /// Paying the exact amount in cash and close the fiscal receipt.
        /// </summary>
        public void CashPayCloseReceipt()
        {
            Do("CashPayCloseReceipt");
        }

        /// <summary>
        /// Closes the opened fiscal receipt. Note: If the storno receipt is opened this command pay the exact amount in cash and close the fiscal receipt.
        /// </summary>
        public void CloseReceipt()
        {
            Do("CloseReceipt");
        }

        /// <summary>
        /// Opens a fiscal receipt assigned to the specified operator
        /// </summary>
        /// <param name="operNum">Symbol from 1 to 20 corresponding to operator's number</param>
        /// <param name="operPass">4 symbols for operator's password</param>
        /// <param name="optionReceiptType">One symbol with value: 
        ///  - '1' - Sale 
        ///  - '0' - Storno</param>
        /// <param name="optionPrintType">1 symbol with value 
        ///  - '0' - Step by step printing 
        ///  - '2' - Postponed printing</param>
        public void OpenReceiptOrStorno(decimal operNum, string operPass, OptionReceiptType optionReceiptType, OptionPrintType optionPrintType)
        {
            Do("OpenReceiptOrStorno", "OperNum", operNum, "OperPass", operPass, "OptionReceiptType", optionReceiptType, "OptionPrintType", optionPrintType);
        }

        /// <summary>
        /// Register the sell (for correction use minus sign in the price field) of article with specified name, price, quantity, VAT class and/or discount/addition on the transaction.
        /// </summary>
        /// <param name="namePLU">36 symbols for article's name</param>
        /// <param name="optionVATClass">1 character for VAT class: 
        ///  - 'A' - VAT Class A 
        ///  - 'B' - VAT Class B 
        ///  - 'C' - VAT Class C 
        ///  - 'D' - VAT Class D</param>
        /// <param name="price">Up to 10 symbols for article's price. Use minus sign '-' for correction</param>
        /// <param name="quantity">Up to 10 symbols for quantity</param>
        /// <param name="discAddP">Up to 7 symbols for percentage of discount/addition. 
        /// Use minus sign '-' for discount</param>
        /// <param name="discAddV">Up to 8 symbols for value of discount/addition. 
        /// Use minus sign '-' for discount</param>
        public void SellPLUwithSpecifiedVAT(string namePLU, OptionVATClass optionVATClass, decimal price, decimal? quantity, decimal? discAddP, decimal? discAddV)
        {
            Do("SellPLUwithSpecifiedVAT", "NamePLU", namePLU, "OptionVATClass", optionVATClass, "Price", price, "Quantity", quantity, "DiscAddP", discAddP, "DiscAddV", discAddV);
        }

        /// <summary>
        /// Registers cash received on account or paid out.
        /// </summary>
        /// <param name="operNum">Symbol from 1 to 20 corresponding to the operator's number</param>
        /// <param name="operPass">4 symbols for operator's password</param>
        /// <param name="amount">1 to 10 symbols for the amount lodged/withdrawn</param>
        public void ReceivedOnAccount_PaidOut(decimal operNum, string operPass, decimal amount)
        {
            Do("ReceivedOnAccount_PaidOut", "OperNum", operNum, "OperPass", operPass, "Amount", amount);
        }

        public void ApplyClientLibraryDefinitions()
        {
            SendDefinitions(XElement.Parse(defs));
        }

        #region Defs
        public string defs = @"<Defs>
  <ServerStartupSettings>
    <Encoding CodePage=""1252"" EncodingName=""Georgian Encoding"" />
    <GenerationTimeStamp>1906171630</GenerationTimeStamp>
    <SignalFD>0</SignalFD>
    <SilentFindDevice>0</SilentFindDevice>
    <EM>0</EM>
  </ServerStartupSettings>
  <Command Name=""CancelReceipt"" CmdByte=""0x39"">
    <FPOperation>Cancel the opened fiscal receipt.</FPOperation>
  </Command>
  <Command Name=""CashDrawerOpen"" CmdByte=""0x2A"">
    <FPOperation>Opens the cash drawer.</FPOperation>
  </Command>
  <Command Name=""CashPayCloseReceipt"" CmdByte=""0x36"">
    <FPOperation>Paying the exact amount in cash and close the fiscal receipt.</FPOperation>
  </Command>
  <Command Name=""ClearDisplay"" CmdByte=""0x24"">
    <FPOperation>Clears the external display.</FPOperation>
  </Command>
  <Command Name=""CloseNonFiscalReceipt"" CmdByte=""0x2F"">
    <FPOperation>Closes the non-fiscal receipt.</FPOperation>
  </Command>
  <Command Name=""CloseReceipt"" CmdByte=""0x38"">
    <FPOperation>Closes the opened fiscal receipt.</FPOperation>
  </Command>
  <Command Name=""ConfirmFiscalization"" CmdByte=""0x41"">
    <FPOperation>Confirm VAT number, type of VAT registration and Fiscal Memory number into the operative memory.</FPOperation>
    <Args>
      <Arg Name=""Password"" Value="""" Type=""Text"" MaxLen=""6"">
        <Desc>6-symbols string</Desc>
      </Arg>
      <Arg Name="""" Value=""2"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <ArgsFormatRaw><![CDATA[ <Password[6]> <;> <'2'> <;> ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""CutPaper"" CmdByte=""0x29"">
    <FPOperation>Start paper cutter. The command works only in fiscal printer devices.</FPOperation>
  </Command>
  <Command Name=""DirectCommand"" CmdByte=""0xF1"">
    <FPOperation>Executes the direct command .</FPOperation>
    <Args>
      <Arg Name=""Input"" Value="""" Type=""Text"" MaxLen=""200"">
        <Desc>Raw request to FP</Desc>
      </Arg>
    </Args>
    <Response ACK=""false"">
      <Res Name=""Output"" Value="""" Type=""Text"" MaxLen=""200"">
        <Desc>FP raw response</Desc>
      </Res>
    </Response>
  </Command>
  <Command Name=""DisplayDateTime"" CmdByte=""0x28"">
    <FPOperation>Shows the current date and time on the external display.</FPOperation>
  </Command>
  <Command Name=""DisplayTextLine1"" CmdByte=""0x25"">
    <FPOperation>Shows a 20-symbols text in the upper external display line.</FPOperation>
    <Args>
      <Arg Name=""Text"" Value="""" Type=""Text"" MaxLen=""20"">
        <Desc>20 symbols text</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <Text[20]> ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""DisplayTextLine2"" CmdByte=""0x26"">
    <FPOperation>Shows a 20-symbols text in the lower external display line.</FPOperation>
    <Args>
      <Arg Name=""Text"" Value="""" Type=""Text"" MaxLen=""20"">
        <Desc>20 symbols text</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <Text[20]> ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""DisplayTextLines1and2"" CmdByte=""0x27"">
    <FPOperation>Shows a 20-symbols text in the first line and last 20-symbols text in the second line of the external display lines.</FPOperation>
    <Args>
      <Arg Name=""Text"" Value="""" Type=""Text"" MaxLen=""40"">
        <Desc>40 symbols text</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <Text[40]> ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""OpenNonFiscalReceipt"" CmdByte=""0x2E"">
    <FPOperation>Opens a non-fiscal receipt assigned to the specified operator number, operator password and print type.</FPOperation>
    <Args>
      <Arg Name=""OperNum"" Value="""" Type=""Decimal"" MaxLen=""2"">
        <Desc>Symbols from 1 to 20 corresponding to operator's 
number</Desc>
      </Arg>
      <Arg Name=""OperPass"" Value="""" Type=""Text"" MaxLen=""6"">
        <Desc>6 symbols for operator's password</Desc>
      </Arg>
      <Arg Name=""Reserved"" Value=""0"" Type=""OptionHardcoded"" MaxLen=""1"">
        <Meta MinLen=""1"" Compulsory=""false"" ValIndicatingPresence="";"" />
      </Arg>
      <Arg Name=""OptionNonFiscalPrintType"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""Postponed Printing"" Value=""1"" />
          <Option Name=""Step by step printing"" Value=""0"" />
        </Options>
        <Desc>1 symbol with value: 
- '0' - Step by step printing 
- '1' - Postponed Printing</Desc>
        <Meta MinLen=""1"" Compulsory=""false"" ValIndicatingPresence="";"" />
      </Arg>
      <ArgsFormatRaw><![CDATA[ <OperNum[1..2]> <;> <OperPass[6]> {<;> <Reserved['0']> <;> <NonFiscalPrintType[1]>} ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""OpenReceiptOrStorno"" CmdByte=""0x30"">
    <FPOperation>Opens a fiscal receipt assigned to the specified operator</FPOperation>
    <Args>
      <Arg Name=""OperNum"" Value="""" Type=""Decimal"" MaxLen=""2"">
        <Desc>Symbol from 1 to 20 corresponding to operator's number</Desc>
      </Arg>
      <Arg Name=""OperPass"" Value="""" Type=""Text"" MaxLen=""4"">
        <Desc>4 symbols for operator's password</Desc>
      </Arg>
      <Arg Name=""OptionReceiptType"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""Sale"" Value=""1"" />
          <Option Name=""Storno"" Value=""0"" />
        </Options>
        <Desc>One symbol with value: 
 - '1' - Sale 
 - '0' - Storno</Desc>
      </Arg>
      <Arg Name=""Reserved"" Value=""0"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Arg Name=""OptionPrintType"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""Postponed printing"" Value=""2"" />
          <Option Name=""Step by step printing"" Value=""0"" />
        </Options>
        <Desc>1 symbol with value 
 - '0' - Step by step printing 
 - '2' - Postponed printing</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <OperNum[1..2]> <;> <OperPass[4]>  <;> < ReceiptType[1]> <;> <Reserved ['0']> <;> <PrintType[1]>  ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""PaperFeed"" CmdByte=""0x2B"">
    <FPOperation>Feeds one line of paper.</FPOperation>
  </Command>
  <Command Name=""PayExactSum"" CmdByte=""0x35"">
    <FPOperation>Register the payment in the receipt with specified type of payment and exact amount received.</FPOperation>
    <Args>
      <Arg Name=""OptionPaymentType"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""Currency"" Value=""4"" />
          <Option Name=""Payment 0"" Value=""0"" />
          <Option Name=""Payment 1"" Value=""1"" />
          <Option Name=""Payment 2"" Value=""2"" />
          <Option Name=""Payment 3"" Value=""3"" />
        </Options>
        <Desc>1 symbol for payment type: 
 - '0' - Payment 0 
 - '1' - Payment 1 
 - '2' - Payment 2 
 - '3' - Payment 3 
 - '4' - Currency</Desc>
      </Arg>
      <Arg Name=""Option"" Value=""0"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Arg Name=""Amount"" Value=""&quot;"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <ArgsFormatRaw><![CDATA[ <PaymentType[1]> <;> <Option['0']> <;> <Amount['""']>  ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""Payment"" CmdByte=""0x35"">
    <FPOperation>Registers the payment in the receipt with specified type of payment and amount received.</FPOperation>
    <Args>
      <Arg Name=""OptionPaymentType"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""Currency"" Value=""4"" />
          <Option Name=""Payment 0"" Value=""0"" />
          <Option Name=""Payment 1"" Value=""1"" />
          <Option Name=""Payment 2"" Value=""2"" />
          <Option Name=""Payment 3"" Value=""3"" />
        </Options>
        <Desc>1 symbol for payment type: 
 - '0' - Payment 0  
 - '1' - Payment 1  
 - '2' - Payment 2  
 - '3' - Payment 3  
 - '4' - Currency</Desc>
      </Arg>
      <Arg Name=""OptionChange"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""With Change"" Value=""0"" />
          <Option Name=""Without Change"" Value=""1"" />
        </Options>
        <Desc>Default value is 0, 1 symbol with value: 
 - '0 - With Change 
 - '1' - Without Change</Desc>
      </Arg>
      <Arg Name=""Amount"" Value="""" Type=""Decimal"" MaxLen=""10"">
        <Desc>Up to 10 characters for received amount</Desc>
      </Arg>
      <Arg Name=""OptionChangeType"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""Change In Cash"" Value=""0"" />
          <Option Name=""Change In Currency"" Value=""2"" />
          <Option Name=""Same As The payment"" Value=""1"" />
        </Options>
        <Desc>1 symbols with value: 
 - '0' - Change In Cash 
 - '1' - Same As The payment 
 - '2' - Change In Currency</Desc>
        <Meta MinLen=""1"" Compulsory=""false"" ValIndicatingPresence=""*"" />
      </Arg>
      <ArgsFormatRaw><![CDATA[ <PaymentType[1]> <;> <OptionChange[1]> <;> <Amount[1..10]> { <*> <OptionChangeType[1]> } ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""PrintArticleReport"" CmdByte=""0x7E"">
    <FPOperation>Prints an article report with or without zeroing ('Z' or 'X').</FPOperation>
    <Args>
      <Arg Name=""OptionZeroing"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""Without zeroing"" Value=""X"" />
          <Option Name=""Zeroing"" Value=""Z"" />
        </Options>
        <Desc>with following values: 
 - 'Z' - Zeroing 
 - 'X' - Without zeroing</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <OptionZeroing[1]> ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""PrintBarcode"" CmdByte=""0x51"">
    <FPOperation>Prints barcode from type stated by CodeType and CodeLen and with data stated in CodeData field.</FPOperation>
    <Args>
      <Arg Name="""" Value=""P"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Arg Name=""OptionCodeType"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""CODABAR"" Value=""6"" />
          <Option Name=""CODE 128"" Value=""I"" />
          <Option Name=""CODE 39"" Value=""4"" />
          <Option Name=""CODE 93"" Value=""H"" />
          <Option Name=""EAN 13"" Value=""2"" />
          <Option Name=""EAN 8"" Value=""3"" />
          <Option Name=""ITF"" Value=""5"" />
          <Option Name=""UPC A"" Value=""0"" />
          <Option Name=""UPC E"" Value=""1"" />
        </Options>
        <Desc>1 symbol with possible values: 
 - '0' - UPC A 
 - '1' - UPC E 
 - '2' - EAN 13 
 - '3' - EAN 8 
 - '4' - CODE 39 
 - '5' - ITF 
 - '6' - CODABAR 
 - 'H' - CODE 93 
 - 'I' - CODE 128</Desc>
      </Arg>
      <Arg Name=""CodeLen"" Value="""" Type=""Decimal"" MaxLen=""2"">
        <Desc>1..2 bytes for number of bytes according to the table</Desc>
      </Arg>
      <Arg Name=""CodeData"" Value="""" Type=""Text"" MaxLen=""100"">
        <Desc>From 0 to 255 bytes data in range according to the table</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <'P'> <;> <CodeType[1]> <;> <CodeLen[1..2]> <;> <CodeData[100]> ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""PrintBriefFMReportByDate"" CmdByte=""0x7B"">
    <FPOperation>Print a brief FM report by initial and end date.</FPOperation>
    <Args>
      <Arg Name=""StartDate"" Value="""" Type=""DateTime"" MaxLen=""10"" Format=""ddMMyy"">
        <Desc>6 symbols for initial date in the DDMMYY format</Desc>
      </Arg>
      <Arg Name=""EndDate"" Value="""" Type=""DateTime"" MaxLen=""10"" Format=""ddMMyy"">
        <Desc>6 symbols for final date in the DDMMYY format</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <StartDate ""DDMMYY""><;><EndDate ""DDMMYY""> ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""PrintBriefFMReportByNum"" CmdByte=""0x79"">
    <FPOperation>Print a brief FM report by initial and end FM report number.</FPOperation>
    <Args>
      <Arg Name=""StartNum"" Value="""" Type=""Decimal_with_format"" MaxLen=""4"" Format=""0000"">
        <Desc>4 symbols for the initial FM report number included in report, format ####</Desc>
      </Arg>
      <Arg Name=""EndNum"" Value="""" Type=""Decimal_with_format"" MaxLen=""4"" Format=""0000"">
        <Desc>4 symbols for the final FM report number included in report, format ####</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <StartNum[4]><;><EndNum[4]> ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""PrintDailyReport"" CmdByte=""0x7C"">
    <FPOperation>Depending on the parameter prints:   daily fiscal report with zeroing and fiscal memory record, preceded by Electronic Journal report print ('Z');  daily fiscal report without zeroing ('X');</FPOperation>
    <Args>
      <Arg Name=""OptionZeroing"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""Without zeroing"" Value=""X"" />
          <Option Name=""Zeroing"" Value=""Z"" />
        </Options>
        <Desc>with following values: 
 - 'Z' -Zeroing 
 - 'X' - Without zeroing</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <OptionZeroing[1]>  ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""PrintDepartmentReport"" CmdByte=""0x76"">
    <FPOperation>Print a department report with or without zeroing ('Z' or 'X').</FPOperation>
    <Args>
      <Arg Name=""OptionZeroing"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""Without zeroing"" Value=""X"" />
          <Option Name=""Zeroing"" Value=""Z"" />
        </Options>
        <Desc>1 symbol with value: 
 - 'Z' - Zeroing 
 - 'X' - Without zeroing</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <OptionZeroing[1]> ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""PrintDetailedFMReportByDate"" CmdByte=""0x7A"">
    <FPOperation>Prints a detailed FM report by initial and end date.</FPOperation>
    <Args>
      <Arg Name=""StartDate"" Value="""" Type=""DateTime"" MaxLen=""10"" Format=""ddMMyy"">
        <Desc>6 symbols for initial date in the DDMMYY format</Desc>
      </Arg>
      <Arg Name=""EndDate"" Value="""" Type=""DateTime"" MaxLen=""10"" Format=""ddMMyy"">
        <Desc>6 symbols for final date in the DDMMYY format</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <StartDate ""DDMMYY""><;><EndDate ""DDMMYY""> ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""PrintDetailedFMReportByNum"" CmdByte=""0x78"">
    <FPOperation>Print a detailed FM report by initial and end FM report number.</FPOperation>
    <Args>
      <Arg Name=""StartNum"" Value="""" Type=""Decimal_with_format"" MaxLen=""4"" Format=""0000"">
        <Desc>4 symbols for the initial report number included in report, format ####</Desc>
      </Arg>
      <Arg Name=""EndNum"" Value="""" Type=""Decimal_with_format"" MaxLen=""4"" Format=""0000"">
        <Desc>4 symbols for the final report number included in report, format ####</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <StartNum[4]><;><EndNum[4]> ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""PrintDiagnostics"" CmdByte=""0x22"">
    <FPOperation>Prints out a diagnostic receipt.</FPOperation>
  </Command>
  <Command Name=""PrintDiscountOrAddition"" CmdByte=""0x3E"">
    <FPOperation>Percent or value discount/addition over sum of transaction or over subtotal sum specified by field ""Type"".</FPOperation>
    <Args>
      <Arg Name=""OptionType"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""Defined from the device"" Value=""2"" />
          <Option Name=""Over subtotal"" Value=""1"" />
          <Option Name=""Over transaction sum"" Value=""0"" />
        </Options>
        <Desc>1 symbol with value  
- '2' - Defined from the device  
- '1' - Over subtotal 
- '0' - Over transaction sum</Desc>
      </Arg>
      <Arg Name=""OptionSubtotal"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""No"" Value=""0"" />
          <Option Name=""Yes"" Value=""1"" />
        </Options>
        <Desc>1 symbol with value  
 - '1' - Yes  
 - '0' - No</Desc>
      </Arg>
      <Arg Name=""DiscAddV"" Value="""" Type=""Decimal"" MaxLen=""8"">
        <Desc>Up to 8 symbols for the value of the discount/addition. 
Use minus sign '-' for discount</Desc>
        <Meta MinLen=""1"" Compulsory=""false"" ValIndicatingPresence="":"" />
      </Arg>
      <Arg Name=""DiscAddP"" Value="""" Type=""Decimal"" MaxLen=""7"">
        <Desc>Up to 7 symbols for the percentage value of the 
discount/addition. Use minus sign '-' for discount</Desc>
        <Meta MinLen=""1"" Compulsory=""false"" ValIndicatingPresence="","" />
      </Arg>
      <ArgsFormatRaw><![CDATA[<Type[1]> <;> <OptionSubtotal[1]> {<':'> <DiscAddV[1..8]>} {<','> <DiscAddP[1..7]>} ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""PrintEJ"" CmdByte=""0x7C"">
    <FPOperation>Print or store Electronic Journal report with all documents.</FPOperation>
    <Args>
      <Arg Name="""" Value=""J1"" Type=""OptionHardcoded"" MaxLen=""2"" />
      <Arg Name="""" Value=""*"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <ArgsFormatRaw><![CDATA[ <'J1'> <;> <'*'> ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""PrintEJByDate"" CmdByte=""0x7C"">
    <FPOperation>Printing Electronic Journal Report from Report initial date to report Final date.</FPOperation>
    <Args>
      <Arg Name="""" Value=""J1"" Type=""OptionHardcoded"" MaxLen=""2"" />
      <Arg Name="""" Value=""D"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Arg Name=""StartRepFromDate"" Value="""" Type=""DateTime"" MaxLen=""10"" Format=""ddMMyy"">
        <Desc>6 symbols for initial date in the DDMMYY format</Desc>
      </Arg>
      <Arg Name=""EndRepFromDate"" Value="""" Type=""DateTime"" MaxLen=""10"" Format=""ddMMyy"">
        <Desc>6 symbols for final date in the DDMMYY format</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[<'J1'> <;> <'D'> <;> <StartRepFromDate""DDMMYY""> <;> <EndRepFromDate""DDMMYY""> ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""PrintEJByReceiptNumFromZrep"" CmdByte=""0x7C"">
    <FPOperation>Printing Electronic Journal Report from receipt number to receipt number.</FPOperation>
    <Args>
      <Arg Name="""" Value=""J1"" Type=""OptionHardcoded"" MaxLen=""2"" />
      <Arg Name="""" Value=""N"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Arg Name=""ZrepNum"" Value="""" Type=""Text"" MaxLen=""4"">
        <Desc>4 symbols for Z report number</Desc>
      </Arg>
      <Arg Name=""StartReceiptNum"" Value="""" Type=""Decimal_with_format"" MaxLen=""6"" Format=""000000 for initial receipt number"">
        <Desc>5 symbols in format ###### for initial receipt number 
included in report.</Desc>
      </Arg>
      <Arg Name=""EndReceiptNum"" Value="""" Type=""Decimal_with_format"" MaxLen=""6"" Format=""000000 for final receipt number included"">
        <Desc>5 symbols in format ###### for final receipt number included 
in report.</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[<'J1'><;><'N'><;><ZrepNum[4]><;> <StartReceiptNum[6]><;><EndReceiptNum[6]> ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""PrintEJByStornoNumFromZrep"" CmdByte=""0x7C"">
    <FPOperation>Printing Electronic Journal Report from receipt number to receipt number.</FPOperation>
    <Args>
      <Arg Name="""" Value=""J1"" Type=""OptionHardcoded"" MaxLen=""2"" />
      <Arg Name="""" Value=""n"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Arg Name=""ZrepNum"" Value="""" Type=""Text"" MaxLen=""4"">
        <Desc>4 symbols for Z report number</Desc>
      </Arg>
      <Arg Name=""StartReceiptNum"" Value="""" Type=""Text"" MaxLen=""6"">
        <Desc>5 symbols for initial daily Storno receipt 
number</Desc>
      </Arg>
      <Arg Name=""EndReceiptNum"" Value="""" Type=""Text"" MaxLen=""6"">
        <Desc>5 symbols for final daily Storno receipt 
number</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <'J1'><;><'n'><;><ZrepNum[4]><;><StartReceiptNum[6]> <;><EndReceiptNum[6]> ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""PrintEJByZBlocks"" CmdByte=""0x7C"">
    <FPOperation>Print or store Electronic Journal Report from by number of Z report blocks.</FPOperation>
    <Args>
      <Arg Name="""" Value=""J1"" Type=""OptionHardcoded"" MaxLen=""2"" />
      <Arg Name="""" Value=""Z"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Arg Name=""StartZNum"" Value="""" Type=""Decimal_with_format"" MaxLen=""4"" Format=""0000"">
        <Desc>4 symbols for initial number report in format ####</Desc>
      </Arg>
      <Arg Name=""EndZNum"" Value="""" Type=""Decimal_with_format"" MaxLen=""4"" Format=""0000"">
        <Desc>4 symbols for final number report in format ####</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <'J1'> <;> <'Z'> <;> <StartZNum[4]> <;> <EndZNum[4]> ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""PrintEJreportByRecNum"" CmdByte=""0x7C"">
    <FPOperation>Printing Electronic Journal Report from receipt number to receipt number.</FPOperation>
    <Args>
      <Arg Name="""" Value=""J0"" Type=""OptionHardcoded"" MaxLen=""2"" />
      <Arg Name="""" Value=""n"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Arg Name=""ZrepNum"" Value="""" Type=""Text"" MaxLen=""4"">
        <Desc>4 symbols for Z report number</Desc>
      </Arg>
      <Arg Name=""StartNum"" Value="""" Type=""Decimal_with_format"" MaxLen=""5"" Format=""00000"">
        <Desc>5 symbols for initial receipt number included in report, format #####</Desc>
      </Arg>
      <Arg Name=""EndNum"" Value="""" Type=""Decimal_with_format"" MaxLen=""5"" Format=""00000"">
        <Desc>5 symbols for final receipt number included in report, format #####</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <'J0'><;><'n'><;><ZrepNum[4]><;><StartNum[5]><;><EndNum[5]> ]]></ArgsFormatRaw>
    </Args>
    <Response ACK=""true"" ACK_PLUS=""true"" />
  </Command>
  <Command Name=""PrintLogo"" CmdByte=""0x6C"">
    <FPOperation>Prints the programmed graphical logo with the stated number.</FPOperation>
    <Args>
      <Arg Name=""Number"" Value="""" Type=""Decimal"" MaxLen=""2"">
        <Desc>Number of logo to be printed. If missing, prints logo with number 0</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <Number[1..2]>  ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""PrintOperatorReport"" CmdByte=""0x7D"">
    <FPOperation>Prints an operator's report for a specified operator (0 = all operators) with or without zeroing ('Z' or 'X'). When a 'Z' value is specified the report should include all operators.</FPOperation>
    <Args>
      <Arg Name=""OptionZeroing"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""Without zeroing"" Value=""X"" />
          <Option Name=""Zeroing"" Value=""Z"" />
        </Options>
        <Desc>with following values: 
 - 'Z' - Zeroing 
 - 'X' - Without zeroing</Desc>
      </Arg>
      <Arg Name=""Number"" Value="""" Type=""Decimal"" MaxLen=""2"">
        <Desc>Symbols from 0 to 20 corresponding to operator's number 
,0 for all operators</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <OptionZeroing[1]> <;> <Number[1..2]> ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""PrintSpecialEventsFMReport"" CmdByte=""0x77"">
    <FPOperation>Print all special FM events report.</FPOperation>
  </Command>
  <Command Name=""PrintText"" CmdByte=""0x37"">
    <FPOperation>Prints a free text.</FPOperation>
    <Args>
      <Arg Name=""Text"" Value="""" Type=""Text"" MaxLen=""64"">
        <Desc>Free text - TextLength symbols</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <Text[TextLength]> ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""ProgDecimalPointPosition"" CmdByte=""0x43"">
    <FPOperation>Stores a block containing the number format into the fiscal memory. Print the current status on the printer.</FPOperation>
    <Args>
      <Arg Name=""Password"" Value="""" Type=""Text"" MaxLen=""6"">
        <Desc>6-symbol string</Desc>
      </Arg>
      <Arg Name=""OptionDecimalPointPosition"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""Fractions"" Value=""2"" />
          <Option Name=""Whole numbers"" Value=""0"" />
        </Options>
        <Desc>1 symbol with values: 
 - '0'- Whole numbers 
 - '2' - Fractions</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ < Password [6]> <;> <DecimalPointPosition[1]> ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""ProgDepartment"" CmdByte=""0x47"">
    <FPOperation>Set data for the stated department number from the internal FD database.</FPOperation>
    <Args>
      <Arg Name=""Number"" Value="""" Type=""Decimal_with_format"" MaxLen=""2"" Format=""00"">
        <Desc>2 characters with leading zeroes in format ##</Desc>
      </Arg>
      <Arg Name=""Name"" Value="""" Type=""Text"" MaxLen=""23"">
        <Desc>23 characters</Desc>
      </Arg>
      <Arg Name=""OptionVATClass"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""VAT Class A"" Value=""A"" />
          <Option Name=""VAT Class B"" Value=""B"" />
          <Option Name=""VAT Class C"" Value=""C"" />
          <Option Name=""VAT Class D"" Value=""D"" />
        </Options>
        <Desc>1 symbol for article's VAT class with optional values: 
- 'A' - VAT Class A 
- 'B' - VAT Class B 
- 'C' - VAT Class C 
- 'D' - VAT Class D</Desc>
      </Arg>
      <Arg Name=""Price"" Value="""" Type=""Decimal"" MaxLen=""11"">
        <Desc>1..11 symbols for Departments price</Desc>
      </Arg>
      <Arg Name=""OptionDepPrice"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""Free price disabled"" Value=""0"" />
          <Option Name=""Free price disabled for single transaction"" Value=""4"" />
          <Option Name=""Free price enabled"" Value=""1"" />
          <Option Name=""Free price enabled for single transaction"" Value=""5"" />
          <Option Name=""Limited price"" Value=""2"" />
          <Option Name=""Limited price for single transaction"" Value=""6"" />
        </Options>
        <Desc>1 symbol for Department flags with next value: 
 - '0' - Free price disabled  
 - '1' - Free price enabled  
 - '2' - Limited price 
 - '4' - Free price disabled for single transaction 
 - '5' - Free price enabled for single transaction 
 - '6' - Limited price for single transaction</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <Number[2]> <;> <Name[23]> <;> <OptionVATClass[1]> <;> <Price[1..11]> <;> <OptionDepPrice[1]> ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""ProgDisplayGreetingMessage"" CmdByte=""0x49"">
    <FPOperation>Program the contents of a Dispalay Greeting message.</FPOperation>
    <Args>
      <Arg Name=""OptionLine"" Value=""0"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Arg Name=""DisplayGreetingText"" Value="""" Type=""Text"" MaxLen=""20"">
        <Desc>20 symbols for header/footer line</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[<OptionLine['0']> <;> <DisplayGreetingText[20]> ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""ProgExtDisplay"" CmdByte=""0x46"">
    <FPOperation>Preprograms the external display.</FPOperation>
    <Args>
      <Arg Name=""Password"" Value="""" Type=""Text"" MaxLen=""6"">
        <Desc>A 6-symbol string</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <Password[6]> <NoBytesCom1line[1]> <Com1line[8]> <NoBytesCom2line[1]> <Com2Line[8]> < NoBytesClrDis[1]> <ComClrDis[8]> <NobytesXtrCom[1]> <ComXtrCom[1]> <FlagPrecod[1]> {<PrecodTabl[64]>} ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""ProgFooter"" CmdByte=""0x49"">
    <FPOperation>Program the contents of a footer lines.</FPOperation>
    <Args>
      <Arg Name=""OptionFooterLine"" Value="""" Type=""Option"" MaxLen=""2"">
        <Options>
          <Option Name=""Footer 1"" Value=""F1"" />
          <Option Name=""Footer 2"" Value=""F2"" />
          <Option Name=""Footer 3"" Value=""F3"" />
        </Options>
        <Desc>1 symbol for option footer line: 
 - 'F1' - Footer 1 
 - 'F2' - Footer 2 
 - 'F3' - Footer 3</Desc>
      </Arg>
      <Arg Name=""FooterText"" Value="""" Type=""Text"" MaxLen=""64"">
        <Desc>TextLength symbols for footer line</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[<OptionFooterLine[2]> <;> <FooterText[TextLength]> ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""ProgHeader"" CmdByte=""0x49"">
    <FPOperation>Program the contents of a header lines.</FPOperation>
    <Args>
      <Arg Name=""OptionHeaderLine"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""Header 1"" Value=""1"" />
          <Option Name=""Header 2"" Value=""2"" />
          <Option Name=""Header 3"" Value=""3"" />
          <Option Name=""Header 4"" Value=""4"" />
          <Option Name=""Header 5"" Value=""5"" />
          <Option Name=""Header 6"" Value=""6"" />
          <Option Name=""Header 7"" Value=""7"" />
          <Option Name=""Header 8"" Value=""8"" />
        </Options>
        <Desc>1 symbol with value: 
 - '1' - Header 1 
 - '2' - Header 2 
 - '3' - Header 3 
 - '4' - Header 4 
 - '5' - Header 5 
 - '6' - Header 6 
 - '7' - Header 7 
 - '8' - Header 8</Desc>
      </Arg>
      <Arg Name=""HeaderText"" Value="""" Type=""Text"" MaxLen=""64"">
        <Desc>TextLength symbols for header lines</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[<OptionHeaderLine[1]> <;> <HeaderText[TextLength]> ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""ProgOperator"" CmdByte=""0x4A"">
    <FPOperation>Programs the operator's name and password.</FPOperation>
    <Args>
      <Arg Name=""Number"" Value="""" Type=""Decimal"" MaxLen=""2"">
        <Desc>Symbols from '1' to '20' corresponding to operator's number</Desc>
      </Arg>
      <Arg Name=""Name"" Value="""" Type=""Text"" MaxLen=""20"">
        <Desc>20 symbols for operator's name</Desc>
      </Arg>
      <Arg Name=""Password"" Value="""" Type=""Text"" MaxLen=""4"">
        <Desc>4 symbols for operator's password</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <Number[1..2]> <;> <Name[20]> <;> <Password[4]> ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""ProgParameters"" CmdByte=""0x45"">
    <FPOperation>Programs the number of POS, printing of logo, drawer opening, display mode, cutting permission.</FPOperation>
    <Args>
      <Arg Name=""POSNum"" Value="""" Type=""Decimal_with_format"" MaxLen=""4"" Format=""0000"">
        <Desc>4 symbols for number of POS in format ####</Desc>
      </Arg>
      <Arg Name=""OptionPrintLogo"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""No"" Value=""0"" />
          <Option Name=""Yes"" Value=""1"" />
        </Options>
        <Desc>1 symbol of value  
 - '1' - Yes  
 - '0' - No</Desc>
      </Arg>
      <Arg Name=""OptionAutoOpenDrawer"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""No"" Value=""0"" />
          <Option Name=""Yes"" Value=""1"" />
        </Options>
        <Desc>1 symbol of value  
 - '1' - Yes  
 - '0' - No</Desc>
      </Arg>
      <Arg Name=""OptionAutoCut"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""No"" Value=""0"" />
          <Option Name=""Yes"" Value=""1"" />
        </Options>
        <Desc>1 symbol of value: 
 - '1' - Yes 
 - '0' - No</Desc>
      </Arg>
      <Arg Name=""OptionExternalDispManagement"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""Auto"" Value=""0"" />
          <Option Name=""Manuel"" Value=""1"" />
        </Options>
        <Desc>1 symbol of value: 
 - '1' - Manuel 
 - '0' - Auto</Desc>
      </Arg>
      <Arg Name=""reserved"" Value=""0"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Arg Name=""OptionEnableCurrency"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""No"" Value=""0"" />
          <Option Name=""Yes"" Value=""1"" />
        </Options>
        <Desc>1 symbol of value: 
 - '1' - Yes 
 - '0' - No</Desc>
      </Arg>
      <Arg Name=""OptionWorkOperatorCount"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""More"" Value=""0"" />
          <Option Name=""One"" Value=""1"" />
        </Options>
        <Desc>1 symbol of value: 
 - '1' - One 
 - '0' - More</Desc>
      </Arg>
      <Arg Name=""OptionPrintLanguage"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""English"" Value=""1"" />
          <Option Name=""Georgian"" Value=""0"" />
        </Options>
        <Desc>1 symbol of value   


- '1' - English  
- '0' - Georgian</Desc>
      </Arg>
      <Arg Name=""SalePriceLimit"" Value="""" Type=""Decimal"" MaxLen=""7"">
        <Desc>1 to 7 symbols for price limit of transaction</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <POSNum[4]> <;> <PrintLogo[1]> <;> <AutoOpenDrawer[1]> <;> <AutoCut[1]> <;> <ExternalDispManagement[1]> <;> <reserved['0']> <;> <EnableCurrency[1]> <;> <WorkOperatorCount[1]><;> <PrintLanguage[1]> <;> <SalePriceLimit[1..7]> ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""ProgPayment"" CmdByte=""0x44"">
    <FPOperation>Programs the name of the type of payment.</FPOperation>
    <Args>
      <Arg Name=""OptionPaymentType"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""Currency"" Value=""4"" />
          <Option Name=""Payment 0"" Value=""0"" />
          <Option Name=""Payment 1"" Value=""1"" />
          <Option Name=""Payment 2"" Value=""2"" />
          <Option Name=""Payment 3"" Value=""3"" />
        </Options>
        <Desc>1 symbol for payment type: 
 - '0' - Payment 0  
 - '1' - Payment 1  
 - '2' - Payment 2  
 - '3' - Payment 3  
 - '4' - Currency</Desc>
      </Arg>
      <Arg Name=""Name"" Value="""" Type=""Text"" MaxLen=""10"">
        <Desc>10 symbols for payment type name</Desc>
      </Arg>
      <Arg Name=""Rate"" Value="""" Type=""Text"" MaxLen=""10"">
        <Desc>10 symbols for exchange rate in format 
####.##### 
of the 4
th
 payment type, maximal value 0420.00000</Desc>
        <Meta MinLen=""10"" Compulsory=""false"" ValIndicatingPresence="";"" />
      </Arg>
      <ArgsFormatRaw><![CDATA[ <PaymentType[1]><;><Name[10]>{<;><Rate[10]>} ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""ProgPLU1"" CmdByte=""0x4B"">
    <FPOperation>Programs the general data for a certain article in the internal database. The price may have variable length, while the name field is fixed.</FPOperation>
    <Args>
      <Arg Name=""PLUNum"" Value="""" Type=""Decimal_with_format"" MaxLen=""5"" Format=""00000"">
        <Desc>5 symbols for article number in format: #####</Desc>
      </Arg>
      <Arg Name=""Option"" Value=""1"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Arg Name=""Name"" Value="""" Type=""Text"" MaxLen=""32"">
        <Desc>32 symbols for article name</Desc>
      </Arg>
      <Arg Name=""Price"" Value="""" Type=""Decimal"" MaxLen=""10"">
        <Desc>1 to 10 symbols for article price</Desc>
      </Arg>
      <Arg Name=""OptionPrice"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""Free price is disable valid only programmed price"" Value=""0"" />
          <Option Name=""Free price is enable"" Value=""1"" />
          <Option Name=""Limited price"" Value=""2"" />
        </Options>
        <Desc>1 byte for Price flag with next value: 
 - '0'- Free price is disable valid only programmed price 
 - '1'- Free price is enable 
 - '2'- Limited price</Desc>
      </Arg>
      <Arg Name=""BelongToDepNum"" Value="""" Type=""Decimal_plus_80h"" MaxLen=""2"">
        <Desc>BelongToDepNum + 80h, 1 symbol for article 
department attachment, formed in the following manner:</Desc>
      </Arg>
      <Arg Name=""AvailableQuantity"" Value="""" Type=""Decimal"" MaxLen=""11"">
        <Desc>Up to 11 symbols for available quantity in stock</Desc>
      </Arg>
      <Arg Name=""Barcode"" Value="""" Type=""Text"" MaxLen=""13"">
        <Desc>13 symbols for barcode</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <PLUNum[5]> <;> <Option['1']> <;> <Name[32]> <;> <Price[1..10]> <;> <OptionPrice[1]> <;> <BelongToDepNum[1..2]> <;> <AvailableQuantity[1..11]> <;> <Barcode[13]> ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""ProgPLUbarcode"" CmdByte=""0x4B"">
    <FPOperation>Program the Barcode number for a certain article (item) from the internal database.</FPOperation>
    <Args>
      <Arg Name=""PLUNum"" Value="""" Type=""Decimal_with_format"" MaxLen=""5"" Format=""00000"">
        <Desc>5 symbols for article number in format: #####</Desc>
      </Arg>
      <Arg Name=""Option"" Value=""3"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Arg Name=""Barcode"" Value="""" Type=""Text"" MaxLen=""13"">
        <Desc>13 symbols for barcode</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <PLUNum[5]><;><Option['3']><;><Barcode[13]> ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""ProgPLUprice"" CmdByte=""0x4B"">
    <FPOperation>Program the price for a certain article (item) from the internal database.</FPOperation>
    <Args>
      <Arg Name=""PLUNum"" Value="""" Type=""Decimal_with_format"" MaxLen=""5"" Format=""00000"">
        <Desc>5 symbols for article number in format: #####</Desc>
      </Arg>
      <Arg Name=""Option"" Value=""4"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Arg Name=""Price"" Value="""" Type=""Decimal"" MaxLen=""10"">
        <Desc>Up to 10 symbols for article price</Desc>
      </Arg>
      <Arg Name=""OptionPrice"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""Free price is disable valid only programmed price"" Value=""0"" />
          <Option Name=""Free price is enable"" Value=""1"" />
          <Option Name=""Limited price"" Value=""2"" />
        </Options>
        <Desc>1 byte for Price flag with next value: 
 - '0'- Free price is disable valid only programmed price 
 - '1'- Free price is enable 
 - '2'- Limited price</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <PLUNum[5]><;><Option['4']><;><Price[1..10]><;><OptionPrice[1]> ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""ProgPLUqty"" CmdByte=""0x4B"">
    <FPOperation>Programs available quantity and Quantiy type for a certain article in the internal database.</FPOperation>
    <Args>
      <Arg Name=""PLUNum"" Value="""" Type=""Decimal_with_format"" MaxLen=""5"" Format=""00000"">
        <Desc>5 symbols for article number in format: #####</Desc>
      </Arg>
      <Arg Name=""Option"" Value=""2"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Arg Name=""AvailableQuantity"" Value="""" Type=""Decimal"" MaxLen=""11"">
        <Desc>Up to 11 symbols for quantity in stock</Desc>
      </Arg>
      <Arg Name=""OptionQuantityType"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""Availability of PLU stock is not monitored"" Value=""0"" />
          <Option Name=""Disable negative quantity"" Value=""1"" />
          <Option Name=""Enable negative quantity"" Value=""2"" />
        </Options>
        <Desc>1 symbol for Quantity flag with next value:  
 - '0'- Availability of PLU stock is not monitored  
 - '1'- Disable negative quantity  
 - '2'- Enable negative quantity</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[<PLUNum[5]><;><Option['2']><;><AvailableQuantity [1..11]> <;> <OptionQuantityType[1]> ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""ProgVATrates"" CmdByte=""0x42"">
    <FPOperation>Stores a block containing the values of the VAT rates into the fiscal memory. Print the values on the printer.</FPOperation>
    <Args>
      <Arg Name=""Password"" Value="""" Type=""Text"" MaxLen=""6"">
        <Desc>6-symbols string</Desc>
      </Arg>
      <Arg Name=""VATrateA"" Value="""" Type=""Decimal_with_format"" MaxLen=""6"" Format=""00.00"">
        <Desc>Value of VAT rate A from 2 to 6 symbols with format ##.##</Desc>
      </Arg>
      <Arg Name=""VATrateB"" Value="""" Type=""Decimal_with_format"" MaxLen=""6"" Format=""00.00"">
        <Desc>Value of VAT rate B from 2 to 6 symbols with format ##.##</Desc>
      </Arg>
      <Arg Name=""VATrateC"" Value="""" Type=""Decimal_with_format"" MaxLen=""6"" Format=""00.00"">
        <Desc>Value of VAT rate C from 2 to 6 symbols with format ##.##</Desc>
      </Arg>
      <Arg Name=""VATrateD"" Value="""" Type=""Decimal_with_format"" MaxLen=""6"" Format=""00.00"">
        <Desc>Value of VAT rate D from 2 to 6 symbols with format ##.##</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <Password[6]> <;> <VATrateA[2..6]> <;> <VATrateB[2..6]> <;> <VATrateC[2..6]> <;> <VATrateD[2..6]>  ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""RawRead"" CmdByte=""0xFF"">
    <FPOperation> Reads raw bytes from FP.</FPOperation>
    <Args>
      <Arg Name=""Count"" Value="""" Type=""Decimal"" MaxLen=""5"">
        <Desc>How many bytes to read if EndChar is not specified</Desc>
      </Arg>
      <Arg Name=""EndChar"" Value="""" Type=""Text"" MaxLen=""1"">
        <Desc>The character marking the end of the data. If present Count parameter is ignored.</Desc>
      </Arg>
    </Args>
    <Response ACK=""false"">
      <Res Name=""Bytes"" Value="""" Type=""Base64"" MaxLen=""100000"">
        <Desc>FP raw response in BASE64 encoded string</Desc>
      </Res>
    </Response>
  </Command>
  <Command Name=""RawWrite"" CmdByte=""0xFE"">
    <FPOperation> Writes raw bytes to FP </FPOperation>
    <Args>
      <Arg Name=""Bytes"" Value="""" Type=""Base64"" MaxLen=""5000"">
        <Desc>The bytes in BASE64 ecoded string to be written to FP</Desc>
      </Arg>
    </Args>
  </Command>
  <Command Name=""ReadCurrentRecInfo"" CmdByte=""0x72"">
    <FPOperation>Read the current status of the receipt.</FPOperation>
    <Response ACK=""false"">
      <Res Name=""OptionIsReceiptOpened"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""No"" Value=""0"" />
          <Option Name=""Yes"" Value=""1"" />
        </Options>
        <Desc>1 symbol with value: 
 - '0' - No 
 - '1' - Yes</Desc>
      </Res>
      <Res Name=""OptionReceiptType"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""Sale"" Value=""1"" />
          <Option Name=""Storno"" Value=""0"" />
        </Options>
        <Desc>One symbol with value: 
 - '1' - Sale 
 - '0' - Storno</Desc>
      </Res>
      <Res Name=""SalesNumber"" Value="""" Type=""Text"" MaxLen=""3"">
        <Desc>3 symbols for number of sales</Desc>
      </Res>
      <Res Name=""ImpSTVATGrA"" Value="""" Type=""Decimal"" MaxLen=""11"">
        <Desc>1..11 symbols for subtotal from imported goods by VAT groups</Desc>
      </Res>
      <Res Name=""ImpSTVATGrB"" Value="""" Type=""Decimal"" MaxLen=""11"">
        <Desc>1..11 symbols for subtotal from imported goods by VAT groups</Desc>
      </Res>
      <Res Name=""ImpSTVATGrC"" Value="""" Type=""Decimal"" MaxLen=""11"">
        <Desc>1..11 symbols for subtotal from imported goods by VAT groups</Desc>
      </Res>
      <Res Name=""ImpSTVATGrD"" Value="""" Type=""Decimal"" MaxLen=""11"">
        <Desc>1..11 symbols for subtotal from imported goods by VAT groups</Desc>
      </Res>
      <Res Name=""OptionInitiatedPayment"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""initiated payment"" Value=""1"" />
          <Option Name=""not initiated payment"" Value=""0"" />
        </Options>
        <Desc>1 symbol with value: 
 - '1' - initiated payment 
 - '0' - not initiated payment</Desc>
      </Res>
      <Res Name=""OptionFinalizedPayment"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""finalized payment"" Value=""1"" />
          <Option Name=""not finalized payment"" Value=""0"" />
        </Options>
        <Desc>1 symbol with value: 
 - '1' - finalized payment 
 - '0' - not finalized payment</Desc>
      </Res>
      <Res Name=""OptionPowerDownInReceipt"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""No"" Value=""0"" />
          <Option Name=""Yes"" Value=""1"" />
        </Options>
        <Desc>1 symbol with value: 
- '0' - No 
- '1' - Yes</Desc>
      </Res>
      <Res Name=""ChangeAmount"" Value="""" Type=""Text"" MaxLen=""11"">
        <Desc>1..11 symbols the amount of the due change in the stated 
payment type</Desc>
      </Res>
      <Res Name=""OptionChangeType"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""Change In Cash"" Value=""0"" />
          <Option Name=""Change In Currency"" Value=""2"" />
          <Option Name=""Same As The payment"" Value=""1"" />
        </Options>
        <Desc>1 symbols with value: 
 - '0' - Change In Cash 
 - '1' - Same As The payment 
 - '2' - Change In Currency</Desc>
      </Res>
      <ResFormatRaw><![CDATA[<IsReceiptOpened[1]> <;> {< ReceiptType[1]><;><SalesNumber[3]> <;><ImpSTVATGrA[1..11]> <;> <ImpSTVATGrB[1..11]><;><ImpSTVATGrC[1..11]> <;> <ImpSTVATGrD[1..11]> <;> < InitiatedPayment [1]> <;><FinalizedPayment [1]> <;> <PowerDownInReceipt [1]> <;> <ChangeAmount [11]> <;> <OptionChangeType[1] }]]></ResFormatRaw>
    </Response>
  </Command>
  <Command Name=""ReadDailyCounters"" CmdByte=""0x6E"">
    <FPOperation>Provides information about the total fiscal counters and last Z- report date and time.</FPOperation>
    <Args>
      <Arg Name="""" Value=""5"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <ArgsFormatRaw><![CDATA[ <'5'> ]]></ArgsFormatRaw>
    </Args>
    <Response ACK=""false"">
      <Res Name="""" Value=""5"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Res Name=""TotalReceipts"" Value="""" Type=""Decimal"" MaxLen=""5"">
        <Desc>5 symbols for total number of fiscal receipts</Desc>
      </Res>
      <Res Name=""TotalStorno"" Value="""" Type=""Decimal"" MaxLen=""5"">
        <Desc>5 symbols for total number of Storno receipts</Desc>
      </Res>
      <Res Name=""NumLastFMBlock"" Value="""" Type=""Decimal"" MaxLen=""5"">
        <Desc>Up to 5 symbols for number of the last FM report</Desc>
      </Res>
      <Res Name=""NumEJ"" Value="""" Type=""Decimal"" MaxLen=""5"">
        <Desc>Up to 5 symbols for number of EJ</Desc>
      </Res>
      <Res Name=""DateTime"" Value="""" Type=""DateTime"" MaxLen=""10"" Format=""dd-MM-yyyy HH:mm"">
        <Desc>16 symbols for date and time of the last block storage in FM in format 
""DD-MM-YYYY HH:MM""</Desc>
      </Res>
      <ResFormatRaw><![CDATA[<'5'> <;> <TotalReceipts[1..5]> <;> <TotalStorno[1..5]> <;> <NumLastFMBlock[1..5]> <;> <NumEJ[1..5]> <;> <DateTime ""DD-MM-YYYY HH:MM"">]]></ResFormatRaw>
    </Response>
  </Command>
  <Command Name=""ReadDailyCountersByOperator"" CmdByte=""0x6F"">
    <FPOperation>Read the last operator's report number and date and time.</FPOperation>
    <Args>
      <Arg Name="""" Value=""5"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Arg Name=""OperNum"" Value="""" Type=""Decimal"" MaxLen=""2"">
        <Desc>Symbols from 1 to 20 corresponding to 
operator's number</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <'5'> <;> <OperNum[1..2]> ]]></ArgsFormatRaw>
    </Args>
    <Response ACK=""false"">
      <Res Name="""" Value=""5"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Res Name=""OperNum"" Value="""" Type=""Decimal"" MaxLen=""2"">
        <Desc>Symbols from 1 to 20 corresponding to operator's number</Desc>
      </Res>
      <Res Name=""WorkOperatorsCounter"" Value="""" Type=""Decimal"" MaxLen=""5"">
        <Desc>Up to 5 symbols for number of the work operators</Desc>
      </Res>
      <Res Name=""LastOperatorReportDateTime"" Value="""" Type=""DateTime"" MaxLen=""10"" Format=""dd-MM-yyyy HH:mm"">
        <Desc>16 symbols for date and time of the last operator's report in 
format DD-MM-YYYY HH:MM</Desc>
      </Res>
      <ResFormatRaw><![CDATA[<'5'> <;> <OperNum[1..2]> <;> <WorkOperatorsCounter[1..5]> <;> <LastOperatorReportDateTime ""DD-MM-YYYY HH:MM"">]]></ResFormatRaw>
    </Response>
  </Command>
  <Command Name=""ReadDailyGeneralRegistersByOperator"" CmdByte=""0x6F"">
    <FPOperation>Read the total number of customers, discounts, additions, corrections and accumulated amounts by specified operator.</FPOperation>
    <Args>
      <Arg Name="""" Value=""1"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Arg Name=""OperNum"" Value="""" Type=""Decimal"" MaxLen=""2"">
        <Desc>Symbols from 1 to 20 corresponding to operator's number</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <'1'><;><OperNum[1..2]> ]]></ArgsFormatRaw>
    </Args>
    <Response ACK=""false"">
      <Res Name="""" Value=""1"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Res Name=""OperNum"" Value="""" Type=""Decimal"" MaxLen=""2"">
        <Desc>Symbols from 1 to 20 corresponding to operator's number</Desc>
      </Res>
      <Res Name=""FiscalReceipt"" Value="""" Type=""Decimal"" MaxLen=""5"">
        <Desc>1..5 symbols for daily number of fiscal receipts</Desc>
      </Res>
      <Res Name=""StornoReceipt"" Value="""" Type=""Decimal"" MaxLen=""5"">
        <Desc>1..5 symbols for daily number of Storno receipts</Desc>
      </Res>
      <Res Name=""DiscountsNum"" Value="""" Type=""Text"" MaxLen=""5"">
        <Desc>Up to 1..5 symbols for number of discounts</Desc>
      </Res>
      <Res Name=""DiscountsAmount"" Value="""" Type=""Text"" MaxLen=""11"">
        <Desc>Up to 1..11 symbols for accumulated amount of discounts</Desc>
      </Res>
      <Res Name=""AdditionsNum"" Value="""" Type=""Text"" MaxLen=""5"">
        <Desc>Up to 1..5 symbols for number of additions</Desc>
      </Res>
      <Res Name=""AdditionsAmount"" Value="""" Type=""Text"" MaxLen=""11"">
        <Desc>Up to 1..11 symbols for accumulated amount of additions</Desc>
      </Res>
      <ResFormatRaw><![CDATA[<'1'><;><OperNum[1..2]> <;> < FiscalReceipt [1..5]> <;> < StornoReceipt[1..5]> <;> <DiscountsNum[5]> <;> <DiscountsAmount[11]> <;> <AdditionsNum[5]> <;> <AdditionsAmount[11]> <;>]]></ResFormatRaw>
    </Response>
  </Command>
  <Command Name=""ReadDailyPO"" CmdByte=""0x6E"">
    <FPOperation>Provides information about the PO amounts by type of payment and the total number of operations.</FPOperation>
    <Args>
      <Arg Name="""" Value=""3"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <ArgsFormatRaw><![CDATA[ <'3'> ]]></ArgsFormatRaw>
    </Args>
    <Response ACK=""false"">
      <Res Name="""" Value=""3"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Res Name=""AmountPayment"" Value="""" Type=""Text"" MaxLen=""11"">
        <Desc>1...11 symbols for PO amount by type of payment</Desc>
      </Res>
      <Res Name=""NumPO"" Value="""" Type=""Decimal"" MaxLen=""5"">
        <Desc>1..5 symbols for the total number of operations</Desc>
      </Res>
      <ResFormatRaw><![CDATA[<'3'> <;> <AmountPayment[11]> <;> <NumPO[1..5]> <;>]]></ResFormatRaw>
    </Response>
  </Command>
  <Command Name=""ReadDailyPObyOperator"" CmdByte=""0x6F"">
    <FPOperation>Provides information about the PO and the total number of operations by specified operator.</FPOperation>
    <Args>
      <Arg Name="""" Value=""3"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Arg Name=""OperNum"" Value="""" Type=""Decimal"" MaxLen=""2"">
        <Desc>Symbols from 1 to 20corresponding to operator's 
number</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <'3'> <;> <OperNum[1..2]> ]]></ArgsFormatRaw>
    </Args>
    <Response ACK=""false"">
      <Res Name="""" Value=""3"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Res Name=""OperNum"" Value="""" Type=""Decimal"" MaxLen=""2"">
        <Desc>Symbols from 1 to 20 corresponding to operator's number</Desc>
      </Res>
      <Res Name=""AmountPO_Payments"" Value="""" Type=""Text"" MaxLen=""11"">
        <Desc>Up to 1..11 symbols for the PO by type of payment</Desc>
      </Res>
      <Res Name=""NumPO"" Value="""" Type=""Text"" MaxLen=""5"">
        <Desc>5 symbols for the total number of operations</Desc>
      </Res>
      <ResFormatRaw><![CDATA[<'3'> <;> <OperNum[1..2]> <;> <AmountPO_Payments[11]> <;> <NumPO[5]>]]></ResFormatRaw>
    </Response>
  </Command>
  <Command Name=""ReadDailyRA"" CmdByte=""0x6E"">
    <FPOperation>Provides information about the RA amounts by type of payment and the total number of operations.</FPOperation>
    <Args>
      <Arg Name="""" Value=""2"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <ArgsFormatRaw><![CDATA[ <'2'> ]]></ArgsFormatRaw>
    </Args>
    <Response ACK=""false"">
      <Res Name="""" Value=""2"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Res Name=""AmountPayment"" Value="""" Type=""Decimal"" MaxLen=""11"">
        <Desc>1..11 symbols for RA amounts</Desc>
      </Res>
      <Res Name=""NumRA"" Value="""" Type=""Decimal"" MaxLen=""5"">
        <Desc>1..5 symbols for the total number of operations</Desc>
      </Res>
      <ResFormatRaw><![CDATA[<'2'> <;> <AmountPayment[1..11]> <;> <NumRA[1..5]>]]></ResFormatRaw>
    </Response>
  </Command>
  <Command Name=""ReadDailyRAbyOperator"" CmdByte=""0x6F"">
    <FPOperation>Provides information about the RA and the total number of operations by specified operator.</FPOperation>
    <Args>
      <Arg Name="""" Value=""2"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Arg Name=""OperNum"" Value="""" Type=""Decimal"" MaxLen=""2"">
        <Desc>Symbols from 1 to 20corresponding to operator's 
number</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <'2'> <;> <OperNum[1..2]> ]]></ArgsFormatRaw>
    </Args>
    <Response ACK=""false"">
      <Res Name="""" Value=""2"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Res Name=""OperNum"" Value="""" Type=""Text"" MaxLen=""2"">
        <Desc>Symbols from 1 to 20 corresponding to operator's number</Desc>
      </Res>
      <Res Name=""AmountRA_Payments"" Value="""" Type=""Text"" MaxLen=""11"">
        <Desc>Up to 1..11 symbols for the RA by type of payment</Desc>
      </Res>
      <Res Name=""NumRA"" Value="""" Type=""Text"" MaxLen=""5"">
        <Desc>5 symbols for the total number of operations</Desc>
      </Res>
      <ResFormatRaw><![CDATA[<'2'> <;> <OperNum[2]> <;> <AmountRA_Payments[11]> <;> <NumRA[5]>]]></ResFormatRaw>
    </Response>
  </Command>
  <Command Name=""ReadDailyRecAmounts"" CmdByte=""0x6E"">
    <FPOperation>Provides information about the amounts received from sales and storno change.</FPOperation>
    <Args>
      <Arg Name="""" Value=""4"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <ArgsFormatRaw><![CDATA[ <'4'> ]]></ArgsFormatRaw>
    </Args>
    <Response ACK=""false"">
      <Res Name="""" Value=""4"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Res Name=""AmountPaymentCash"" Value="""" Type=""Decimal"" MaxLen=""11"">
        <Desc>1..11 symbols for amount received from sales or storno change by cash</Desc>
      </Res>
      <Res Name=""AmountPaymentOthers"" Value="""" Type=""Decimal"" MaxLen=""11"">
        <Desc>1..11 symbols for amount received from sales or storno change by others 
payment</Desc>
      </Res>
      <ResFormatRaw><![CDATA[<'4'> <;> <AmountPaymentCash[1..11]> <;> <AmountPaymentOthers[1..11]>]]></ResFormatRaw>
    </Response>
  </Command>
  <Command Name=""ReadDailyReceivedSalesAmountsByOperator"" CmdByte=""0x6F"">
    <FPOperation>Read the amounts received from sales by type of payment and specified operator.</FPOperation>
    <Args>
      <Arg Name="""" Value=""4"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Arg Name=""OperNum"" Value="""" Type=""Decimal"" MaxLen=""2"">
        <Desc>Symbols from 1 to 20 corresponding to operator's 
number</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <'4'> <;> <OperNum[1..2]> ]]></ArgsFormatRaw>
    </Args>
    <Response ACK=""false"">
      <Res Name="""" Value=""4"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Res Name=""OperNum"" Value="""" Type=""Decimal"" MaxLen=""2"">
        <Desc>Symbols from 1 to 20 corresponding to operator's number</Desc>
      </Res>
      <Res Name=""AmountPayment"" Value="""" Type=""Decimal"" MaxLen=""11"">
        <Desc>1..11 symbols for amount received from sales or Storno change by 
cash</Desc>
      </Res>
      <Res Name=""AmountPaymentOthers"" Value="""" Type=""Decimal"" MaxLen=""11"">
        <Desc>1..11 symbols for amount received from sales or Storno change by 
others payment</Desc>
      </Res>
      <ResFormatRaw><![CDATA[<'4'> <;> <OperNum[1..2]> <;> <AmountPayment[1..11]> <;> <AmountPaymentOthers[1..11]>]]></ResFormatRaw>
    </Response>
  </Command>
  <Command Name=""ReadDailyReturned"" CmdByte=""0x6E"">
    <FPOperation>Provides information about the amounts returned as Storno or sales change.</FPOperation>
    <Args>
      <Arg Name="""" Value=""6"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <ArgsFormatRaw><![CDATA[ <'6'> ]]></ArgsFormatRaw>
    </Args>
    <Response ACK=""false"">
      <Res Name="""" Value=""6"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Res Name=""AmountPayment"" Value="""" Type=""Decimal"" MaxLen=""11"">
        <Desc>1..11 symbols for amount received from sales or Storno change by 
cash</Desc>
      </Res>
      <Res Name=""AmountPaymentOthers"" Value="""" Type=""Decimal"" MaxLen=""11"">
        <Desc>1..11 symbols for amount received from sales or Storno change by 
others payment</Desc>
      </Res>
      <ResFormatRaw><![CDATA[<'6'> <;> <AmountPayment[1..11]> <;> <AmountPaymentOthers[1..11]>]]></ResFormatRaw>
    </Response>
  </Command>
  <Command Name=""ReadDailyReturnedAmounts"" CmdByte=""0x6F"">
    <FPOperation>Read information about the amounts returned</FPOperation>
    <Args>
      <Arg Name="""" Value=""6"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Arg Name=""OperNum"" Value="""" Type=""Decimal"" MaxLen=""2"">
        <Desc>Symbols from 1 to 20 corresponding to operator's 
number</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <'6'> <;> <OperNum[1..2]> ]]></ArgsFormatRaw>
    </Args>
    <Response ACK=""false"">
      <Res Name="""" Value=""6"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Res Name=""OperNum"" Value="""" Type=""Decimal"" MaxLen=""2"">
        <Desc>Symbols from 1 to 20 corresponding to operator's number</Desc>
      </Res>
      <Res Name=""AmountPayment"" Value="""" Type=""Text"" MaxLen=""11"">
        <Desc>1..11 symbols for amount received from sales or Storno change by 
cash</Desc>
      </Res>
      <Res Name=""AmountPaymentOthers"" Value="""" Type=""Text"" MaxLen=""11"">
        <Desc>1..11 symbols for amount received from sales or Storno change by 
others payment</Desc>
      </Res>
      <ResFormatRaw><![CDATA[<'6'> <;> <OperNum[1..2]> <;> <AmountPayment[11]> <;> <AmountPaymentOthers[11]>]]></ResFormatRaw>
    </Response>
  </Command>
  <Command Name=""ReadDailySaleAndStornoAmountsByVAT"" CmdByte=""0x6D"">
    <FPOperation>Provides information about the accumulated amount by VAT group.</FPOperation>
    <Response ACK=""false"">
      <Res Name=""SaleAmountVATGrA"" Value="""" Type=""Text"" MaxLen=""11"">
        <Desc>11 symbols for the amount accumulated from sales by VAT group</Desc>
      </Res>
      <Res Name=""SaleAmountVATGrB"" Value="""" Type=""Text"" MaxLen=""11"">
        <Desc>11 symbols for the amount accumulated from sales by VAT group</Desc>
      </Res>
      <Res Name=""SaleAmountVATGrC"" Value="""" Type=""Text"" MaxLen=""11"">
        <Desc>11 symbols for the amount accumulated from sales by VAT group</Desc>
      </Res>
      <Res Name=""SaleAmountVATGrD"" Value="""" Type=""Text"" MaxLen=""11"">
        <Desc>11 symbols for the amount accumulated from sales by VAT group</Desc>
      </Res>
      <Res Name=""StornoAmountVATGrA"" Value="""" Type=""Text"" MaxLen=""11"">
        <Desc>11 symbols for the amount accumulated from storno by VAT group</Desc>
      </Res>
      <Res Name=""StornoAmountVATGrB"" Value="""" Type=""Text"" MaxLen=""11"">
        <Desc>11 symbols for the amount accumulated from storno by VAT group</Desc>
      </Res>
      <Res Name=""StornoAmountVATGrC"" Value="""" Type=""Text"" MaxLen=""11"">
        <Desc>11 symbols for the amount accumulated from storno by VAT group</Desc>
      </Res>
      <Res Name=""StornoAmountVATGrD"" Value="""" Type=""Text"" MaxLen=""11"">
        <Desc>11 symbols for the amount accumulated from storno by VAT group</Desc>
      </Res>
      <ResFormatRaw><![CDATA[<SaleAmountVATGrA[11]> <;> <SaleAmountVATGrB[11]> <;> <SaleAmountVATGrC[11]> <;> <SaleAmountVATGrD[11]> <;> <StornoAmountVATGrA[11]> <;> <StornoAmountVATGrB[11]> <;> <StornoAmountVATGrC[11]> <;> <StornoAmountVATGrD[11]> <;>]]></ResFormatRaw>
    </Response>
  </Command>
  <Command Name=""ReadDateTime"" CmdByte=""0x68"">
    <FPOperation>Provides information about the current date and time.</FPOperation>
    <Response ACK=""false"">
      <Res Name=""DateTime"" Value="""" Type=""DateTime"" MaxLen=""10"" Format=""dd-MM-yyyy HH:mm"">
        <Desc>Date Time parameter in format: DD-MM-YYYY HH:MM</Desc>
      </Res>
      <ResFormatRaw><![CDATA[<DateTime ""DD-MM-YYYY HH:MM"">]]></ResFormatRaw>
    </Response>
  </Command>
  <Command Name=""ReadDecimalPoint"" CmdByte=""0x63"">
    <FPOperation>Provides information about the current (the last value stored into the FM) decimal point format.</FPOperation>
    <Response ACK=""false"">
      <Res Name=""OptionDecimalPointPosition"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""Fractions"" Value=""2"" />
          <Option Name=""Whole numbers"" Value=""0"" />
        </Options>
        <Desc>1 symbol with values: 
 - '0'- Whole numbers 
 - '2' - Fractions</Desc>
      </Res>
      <ResFormatRaw><![CDATA[<DecimalPointPosition[1]>]]></ResFormatRaw>
    </Response>
  </Command>
  <Command Name=""ReadDepRegister"" CmdByte=""0x67"">
    <FPOperation>Provides information for the programmed data, the turnover from the stated department number</FPOperation>
    <Args>
      <Arg Name=""DepNum"" Value="""" Type=""Decimal_with_format"" MaxLen=""2"" Format=""00"">
        <Desc>2 symbols for department number in format: ##</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <DepNum[2]> ]]></ArgsFormatRaw>
    </Args>
    <Response ACK=""false"">
      <Res Name=""DepNum"" Value="""" Type=""Decimal_with_format"" MaxLen=""2"" Format=""00"">
        <Desc>2 symbols for department number in format: ##</Desc>
      </Res>
      <Res Name=""DepName"" Value="""" Type=""Text"" MaxLen=""32"">
        <Desc>32 symbols for department name</Desc>
      </Res>
      <Res Name=""OptionVATClass"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""VAT Class A"" Value=""A"" />
          <Option Name=""VAT Class B"" Value=""B"" />
          <Option Name=""VAT Class C"" Value=""C"" />
          <Option Name=""VAT Class D"" Value=""D"" />
        </Options>
        <Desc>1 symbol for article's VAT Class with optional values: 
 - 'A' - VAT Class A 
 - 'B' - VAT Class B 
 - 'C' - VAT Class C 
 - 'D' - VAT Class D</Desc>
      </Res>
      <Res Name=""Price"" Value="""" Type=""Decimal"" MaxLen=""11"">
        <Desc>1..11 symbols for Department price</Desc>
      </Res>
      <Res Name=""OptionDepPrice"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""Free price disabled"" Value=""0"" />
          <Option Name=""Free price disabled for single transaction"" Value=""4"" />
          <Option Name=""Free price enabled"" Value=""1"" />
          <Option Name=""Free price enabled for single transaction"" Value=""5"" />
          <Option Name=""Limited price"" Value=""2"" />
          <Option Name=""Limited price for single transaction"" Value=""6"" />
        </Options>
        <Desc>1 symbol for Department flags with next value: 
 - '0' - Free price disabled  
 - '1' - Free price enabled  
 - '2' - Limited price 
 - '4' - Free price disabled for single transaction 
 - '5' - Free price enabled for single transaction 
 - '6' - Limited price for single transaction</Desc>
      </Res>
      <Res Name=""Turnover"" Value="""" Type=""Decimal"" MaxLen=""11"">
        <Desc>Up to 11 symbols for accumulated turnover of the article</Desc>
      </Res>
      <Res Name=""SoldQuantity"" Value="""" Type=""Decimal"" MaxLen=""11"">
        <Desc>Up to 11 symbols for sold quantity of the department</Desc>
      </Res>
      <Res Name=""TurnoverStorno"" Value="""" Type=""Decimal"" MaxLen=""11"">
        <Desc>1..11 symbols for Storno turnover by this department</Desc>
      </Res>
      <Res Name=""SoldQtyStorno"" Value="""" Type=""Decimal"" MaxLen=""11"">
        <Desc>1..11 symbols for Storno qty</Desc>
      </Res>
      <Res Name=""LastZReportNumber"" Value="""" Type=""Decimal"" MaxLen=""5"">
        <Desc>Up to 5 symbols for the number of last Z Report</Desc>
      </Res>
      <Res Name=""LastZReportDate"" Value="""" Type=""DateTime"" MaxLen=""10"" Format=""dd-MM-yyyy HH:mm"">
        <Desc>16 symbols for date and hour on last Z Report in format  
""DD-MM-YYYY HH:MM""</Desc>
      </Res>
      <ResFormatRaw><![CDATA[<DepNum[2]> <;> <DepName[32]> <;> <OptionVATClass[1]> <;> <Price[1..11]> <;> <OptionDepPrice[1]> <;> < Turnover[1..11]> <;> <SoldQuantity[1..11]> <;> <TurnoverStorno[1..11]> <;> <SoldQtyStorno[1..11]><;><LastZReportNumber[1..5]> <;> <LastZReportDate ""DD-MM-YYYY HH:MM"">]]></ResFormatRaw>
    </Response>
  </Command>
  <Command Name=""ReadEJ"" CmdByte=""0x7C"">
    <FPOperation>Read Electronic Journal report with all documents.</FPOperation>
    <Args>
      <Arg Name="""" Value=""J0"" Type=""OptionHardcoded"" MaxLen=""2"" />
      <Arg Name="""" Value=""*"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <ArgsFormatRaw><![CDATA[ <'J0'> <;> <'*'> ]]></ArgsFormatRaw>
    </Args>
    <Response ACK=""true"" ACK_PLUS=""true"" />
  </Command>
  <Command Name=""ReadEJByDate"" CmdByte=""0x7C"">
    <FPOperation>Read Electronic Journal Report from Report initial date to report Final date.</FPOperation>
    <Args>
      <Arg Name="""" Value=""J0"" Type=""OptionHardcoded"" MaxLen=""2"" />
      <Arg Name="""" Value=""D"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Arg Name=""StartRepFromDate"" Value="""" Type=""DateTime"" MaxLen=""10"" Format=""ddMMyy"">
        <Desc>6 symbols for initial date in the DDMMYY format</Desc>
      </Arg>
      <Arg Name=""EndRepFromDate"" Value="""" Type=""DateTime"" MaxLen=""10"" Format=""ddMMyy"">
        <Desc>6 symbols for final date in the DDMMYY format</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[<'J0'> <;> <'D'> <;> <StartRepFromDate""DDMMYY""> <;> <EndRepFromDate""DDMMYY""> ]]></ArgsFormatRaw>
    </Args>
    <Response ACK=""true"" ACK_PLUS=""true"" />
  </Command>
  <Command Name=""ReadEJByReceiptNumFromZrep"" CmdByte=""0x7C"">
    <FPOperation>Read Electronic Journal Report from receipt number to receipt number.</FPOperation>
    <Args>
      <Arg Name="""" Value=""J0"" Type=""OptionHardcoded"" MaxLen=""2"" />
      <Arg Name="""" Value=""N"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Arg Name=""ZrepNum"" Value="""" Type=""Text"" MaxLen=""4"">
        <Desc>4 symbols for Z report number</Desc>
      </Arg>
      <Arg Name=""StartRcpNum"" Value="""" Type=""Decimal_with_format"" MaxLen=""6"" Format=""000000"">
        <Desc>6 symbols for initial receipt number included in report in format ######</Desc>
      </Arg>
      <Arg Name=""EndRcpNum"" Value="""" Type=""Decimal_with_format"" MaxLen=""6"" Format=""000000"">
        <Desc>6 symbols for final receipt number included in report in format ######</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[<'J0'><;><'N'><;><ZrepNum[4]><;> <StartRcpNum[6]><;><EndRcpNum[6]> ]]></ArgsFormatRaw>
    </Args>
    <Response ACK=""true"" ACK_PLUS=""true"" />
  </Command>
  <Command Name=""ReadEJByZBlocks"" CmdByte=""0x7C"">
    <FPOperation>Read Electronic Journal Report from by number of Z report blocks.</FPOperation>
    <Args>
      <Arg Name="""" Value=""J0"" Type=""OptionHardcoded"" MaxLen=""2"" />
      <Arg Name="""" Value=""Z"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Arg Name=""StartZNum"" Value="""" Type=""Decimal_with_format"" MaxLen=""4"" Format=""0000"">
        <Desc>4 symbols for initial number report in format ####</Desc>
      </Arg>
      <Arg Name=""EndZNum"" Value="""" Type=""Decimal_with_format"" MaxLen=""4"" Format=""0000"">
        <Desc>4 symbols for final number report in format ####</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <'J0'> <;> <'Z'> <;> <StartZNum[4]> <;> <EndZNum[4]> ]]></ArgsFormatRaw>
    </Args>
    <Response ACK=""true"" ACK_PLUS=""true"" />
  </Command>
  <Command Name=""ReadFMcontent"" CmdByte=""0x75"">
    <FPOperation>Provides consequently information about every single block stored in the FM starting with Acknowledgements and ending with end message.</FPOperation>
    <Response ACK=""true"" ACK_PLUS=""true"" />
  </Command>
  <Command Name=""ReadFooter"" CmdByte=""0x69"">
    <FPOperation>Provide information about the contents of the footer line.</FPOperation>
    <Args>
      <Arg Name=""OptionFooterLine"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""Footer 1"" Value=""F1"" />
          <Option Name=""Footer 2"" Value=""F2"" />
          <Option Name=""Footer 3"" Value=""F3"" />
        </Options>
        <Desc>1 symbol with value: 
 - 'F1' - Footer 1 
 - 'F2' - Footer 2 
 - 'F3' - Footer 3</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <OptionFooterLine[1]> ]]></ArgsFormatRaw>
    </Args>
    <Response ACK=""false"">
      <Res Name=""OptionFooterLine"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""Footer 1"" Value=""F1"" />
          <Option Name=""Footer 2"" Value=""F2"" />
          <Option Name=""Footer 3"" Value=""F3"" />
        </Options>
        <Desc>(Line Number)1 symbol with value: 
 - 'F1' - Footer 1 
 - 'F2' - Footer 2 
 - 'F3' - Footer 3</Desc>
      </Res>
      <Res Name=""FooterText"" Value="""" Type=""Text"" MaxLen=""64"">
        <Desc>LineLength symbols for footer line</Desc>
      </Res>
      <ResFormatRaw><![CDATA[<OptionFooterLine[1]> <;> <FooterText[TextLength]>]]></ResFormatRaw>
    </Response>
  </Command>
  <Command Name=""ReadFreeFMRecords"" CmdByte=""0x74"">
    <FPOperation>Read the number of the remaining free records for Z-report in the Fiscal Memory.</FPOperation>
    <Response ACK=""false"">
      <Res Name=""FreeFMrecords"" Value="""" Type=""Text"" MaxLen=""4"">
        <Desc>4 symbols for the number of free records for Z-report in the FM</Desc>
      </Res>
      <ResFormatRaw><![CDATA[<FreeFMrecords[4]><;>]]></ResFormatRaw>
    </Response>
  </Command>
  <Command Name=""ReadGeneralDailyRegisters"" CmdByte=""0x6E"">
    <FPOperation>Provides information about the number of customers (number of fiscal receipt issued), number of discounts, additions and corrections made and the accumulated amounts.</FPOperation>
    <Args>
      <Arg Name="""" Value=""1"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <ArgsFormatRaw><![CDATA[ <'1'> ]]></ArgsFormatRaw>
    </Args>
    <Response ACK=""false"">
      <Res Name="""" Value=""1"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Res Name=""FiscalReceipt"" Value="""" Type=""Decimal"" MaxLen=""5"">
        <Desc>1..5 symbols for daily number of fiscal receipts</Desc>
      </Res>
      <Res Name=""StornoReceipt"" Value="""" Type=""Decimal"" MaxLen=""5"">
        <Desc>1..5 symbols for daily number of Storno receipts</Desc>
      </Res>
      <Res Name=""DiscountsNum"" Value="""" Type=""Text"" MaxLen=""5"">
        <Desc>Up to 1..5 symbols for number of discounts</Desc>
      </Res>
      <Res Name=""DiscountsAmount"" Value="""" Type=""Text"" MaxLen=""11"">
        <Desc>Up to 1..11 symbols for accumulated amount of discounts</Desc>
      </Res>
      <Res Name=""AdditionsNum"" Value="""" Type=""Text"" MaxLen=""5"">
        <Desc>Up to 1..5 symbols for number of additions</Desc>
      </Res>
      <Res Name=""AdditionsAmount"" Value="""" Type=""Text"" MaxLen=""11"">
        <Desc>Up to 1..11 symbols for accumulated amount of additions</Desc>
      </Res>
      <ResFormatRaw><![CDATA[<'1'> <;> < FiscalReceipt [1..5]> <;> < StornoReceipt[1..5]> <;> <DiscountsNum[5]> <;> <DiscountsAmount[11]> <;> <AdditionsNum[5]> <;> <AdditionsAmount[11]> <;>]]></ResFormatRaw>
    </Response>
  </Command>
  <Command Name=""ReadHeader"" CmdByte=""0x69"">
    <FPOperation>Provides the content of the header lines</FPOperation>
    <Args>
      <Arg Name=""OptionHeaderLine"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""Header 1"" Value=""1"" />
          <Option Name=""Header 2"" Value=""2"" />
          <Option Name=""Header 3"" Value=""3"" />
          <Option Name=""Header 4"" Value=""4"" />
          <Option Name=""Header 5"" Value=""5"" />
          <Option Name=""Header 6"" Value=""6"" />
          <Option Name=""Header 7"" Value=""7"" />
          <Option Name=""Header 8"" Value=""8"" />
        </Options>
        <Desc>1 symbol with value: 
 - '1' - Header 1 
 - '2' - Header 2  


 - '3' - Header 3 
 - '4' - Header 4 
 - '5' - Header 5 
 - '6' - Header 6 
 - '7' - Header 7 
- '8' - Header 8</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <OptionHeaderLine[1]>  ]]></ArgsFormatRaw>
    </Args>
    <Response ACK=""false"">
      <Res Name=""OptionHeaderLine"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""Header 1"" Value=""1"" />
          <Option Name=""Header 2"" Value=""2"" />
          <Option Name=""Header 3"" Value=""3"" />
          <Option Name=""Header 4"" Value=""4"" />
          <Option Name=""Header 5"" Value=""5"" />
          <Option Name=""Header 6"" Value=""6"" />
          <Option Name=""Header 7"" Value=""7"" />
          <Option Name=""Header 8"" Value=""8"" />
        </Options>
        <Desc>(Line Number) 1 symbol with value: 
 - '1' - Header 1 
 - '2' - Header 2 
 - '3' - Header 3 
 - '4' - Header 4 
 - '5' - Header 5 
 - '6' - Header 6 
 - '7' - Header 7 
 - '8' - Header 8</Desc>
      </Res>
      <Res Name=""HeaderText"" Value="""" Type=""Text"" MaxLen=""64"">
        <Desc>TextLength symbols for header lines</Desc>
      </Res>
      <ResFormatRaw><![CDATA[<OptionHeaderLine[1]> <;> <HeaderText[TextLength]>]]></ResFormatRaw>
    </Response>
  </Command>
  <Command Name=""ReadLastDailyReportDate"" CmdByte=""0x73"">
    <FPOperation>Read the date and number of the last Z-report and the last RAM reset event.</FPOperation>
    <Response ACK=""false"">
      <Res Name=""LastZDailyReportDate"" Value="""" Type=""DateTime"" MaxLen=""10"" Format=""dd-MM-yyyy"">
        <Desc>10 symbols for last Z-report date in DD-MM-YYYY format</Desc>
      </Res>
      <Res Name=""NumLastZDailyReport"" Value="""" Type=""Decimal_with_format"" MaxLen=""4"" Format=""0000"">
        <Desc>4 symbols for the number of the last daily report in format ####</Desc>
      </Res>
      <Res Name=""NumLastRAMReset"" Value="""" Type=""Decimal_with_format"" MaxLen=""4"" Format=""0000"">
        <Desc>4 symbols for the number of the lastRAM reset in format ####</Desc>
      </Res>
      <Res Name=""LastServerSession"" Value="""" Type=""DateTime"" MaxLen=""10"" Format=""dd-MM-yyyy"">
        <Desc>10 symbols for last Z-report date in DD-MM-YYYY HH:MM format</Desc>
      </Res>
      <ResFormatRaw><![CDATA[<LastZDailyReportDate ""DD-MM-YYYY""><;> <NumLastZDailyReport[4]> <;><NumLastRAMReset[4]> <;> <LastServerSession ""DD-MM-YYYY"">]]></ResFormatRaw>
    </Response>
  </Command>
  <Command Name=""ReadLastReceiptNum"" CmdByte=""0x71"">
    <FPOperation>Provides information about the number of the last issued receipt.</FPOperation>
    <Response ACK=""false"">
      <Res Name=""LastReceiptNum"" Value="""" Type=""Decimal_with_format"" MaxLen=""4"" Format=""0000 for the number of last issued fiscal receipt"">
        <Desc>1..4 symbols in format #### for the number of last issued fiscal receipt</Desc>
      </Res>
      <Res Name=""LastStornoNum"" Value="""" Type=""Decimal_with_format"" MaxLen=""4"" Format=""0000 for the number of last issued Storno receipt"">
        <Desc>1..4 symbols in format #### for the number of last issued Storno receipt</Desc>
      </Res>
      <ResFormatRaw><![CDATA[<LastReceiptNum[1..4]> <;> <LastStornoNum[1..4]>]]></ResFormatRaw>
    </Response>
  </Command>
  <Command Name=""ReadOperatorNamePassword"" CmdByte=""0x6A"">
    <FPOperation>Provides information about operator's name and password.</FPOperation>
    <Args>
      <Arg Name=""Number"" Value="""" Type=""Decimal"" MaxLen=""2"">
        <Desc>Symbol from 1 to 20 corresponding to the number of 
operators.</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <Number[1..2]> ]]></ArgsFormatRaw>
    </Args>
    <Response ACK=""false"">
      <Res Name=""Number"" Value="""" Type=""Decimal"" MaxLen=""2"">
        <Desc>Symbol from 1 to 20 corresponding to the number of operator</Desc>
      </Res>
      <Res Name=""Name"" Value="""" Type=""Text"" MaxLen=""20"">
        <Desc>20 symbols for operator's name</Desc>
      </Res>
      <Res Name=""Password"" Value="""" Type=""Text"" MaxLen=""4"">
        <Desc>4 symbols for operator's password</Desc>
      </Res>
      <ResFormatRaw><![CDATA[<Number[1..2]> <;> <Name[20]> <;> <Password[4]>]]></ResFormatRaw>
    </Response>
  </Command>
  <Command Name=""ReadParameters"" CmdByte=""0x65"">
    <FPOperation>Provides information about the number of POS, printing of logo, cash drawer opening, cutting permission, display mode, article report type, Enable/Disable currency in receipt.</FPOperation>
    <Response ACK=""false"">
      <Res Name=""POSNum"" Value="""" Type=""Decimal_with_format"" MaxLen=""4"" Format=""0000"">
        <Desc>(POS Number) 4 symbols for number of POS in format ####</Desc>
      </Res>
      <Res Name=""OptionPrintLogo"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""No"" Value=""0"" />
          <Option Name=""Yes"" Value=""1"" />
        </Options>
        <Desc>(Print Logo) 1 symbol of value: 
 - '1' - Yes 
 - '0' - No</Desc>
      </Res>
      <Res Name=""OptionAutoOpenDrawer"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""No"" Value=""0"" />
          <Option Name=""Yes"" Value=""1"" />
        </Options>
        <Desc>(Auto Open Drawer) 1 symbol of value: 
 - '1' - Yes 
 - '0' - No</Desc>
      </Res>
      <Res Name=""OptionAutoCut"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""No"" Value=""0"" />
          <Option Name=""Yes"" Value=""1"" />
        </Options>
        <Desc>(Auto Cut) 1 symbol of value: 
 - '1' - Yes 
 - '0' - No</Desc>
      </Res>
      <Res Name=""OptionExternalDispManagement"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""Auto"" Value=""0"" />
          <Option Name=""Manuel"" Value=""1"" />
        </Options>
        <Desc>(External Display Management) 1 symbol of value: 
 - '1' - Manuel 
 - '0' - Auto</Desc>
      </Res>
      <Res Name=""Reserved"" Value="""" Type=""Text"" MaxLen=""1"">
        <Desc>1 symbol reserved</Desc>
      </Res>
      <Res Name=""OptionEnableCurrency"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""No"" Value=""0"" />
          <Option Name=""Yes"" Value=""1"" />
        </Options>
        <Desc>(Enable Currency) 1 symbol of value: 
 - '1' - Yes 
 - '0' - No</Desc>
      </Res>
      <Res Name=""OptionWorkOperatorCount"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""More"" Value=""0"" />
          <Option Name=""One"" Value=""1"" />
        </Options>
        <Desc>(One Operator) 1 symbol of value: 
 - '1' - One 
 - '0' - More</Desc>
      </Res>
      <Res Name=""OptionPrintLanguage"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""English"" Value=""1"" />
          <Option Name=""Georgian"" Value=""0"" />
        </Options>
        <Desc>(Language selection, FP only) 1 symbol of value: 
- '1' - English  
- '0' - Georgian</Desc>
      </Res>
      <Res Name=""SalePriceLimit"" Value="""" Type=""Decimal"" MaxLen=""7"">
        <Desc>(Sale Price Limit) 1 to 7 symbols for price limit of transaction</Desc>
      </Res>
      <ResFormatRaw><![CDATA[<POSNum[4]> <;> <PrintLogo[1]> <;> <AutoOpenDrawer[1]> <;> <AutoCut[1]> <;> <ExternalDispManagement[1]> <;><Reserved[1]> <;> <EnableCurrency[1]><;><WorkOperatorCount[1]><;> <PrintLanguage[1]><;><SalePriceLimit [1..7]>]]></ResFormatRaw>
    </Response>
  </Command>
  <Command Name=""ReadPayments"" CmdByte=""0x64"">
    <FPOperation>Provides information about all programmed types of payment, currency name and currency exchange rate.</FPOperation>
    <Response ACK=""false"">
      <Res Name=""NamePaym0"" Value="""" Type=""Text"" MaxLen=""10"">
        <Desc>10 symbols for payment name of type 0</Desc>
      </Res>
      <Res Name=""NamePaym1"" Value="""" Type=""Text"" MaxLen=""10"">
        <Desc>10 symbols for payment name of type 1</Desc>
      </Res>
      <Res Name=""NamePaym2"" Value="""" Type=""Text"" MaxLen=""10"">
        <Desc>10 symbols for payment name of type 2</Desc>
      </Res>
      <Res Name=""NamePaym3"" Value="""" Type=""Text"" MaxLen=""10"">
        <Desc>10 symbols for payment name of type 3</Desc>
      </Res>
      <Res Name=""Currency"" Value="""" Type=""Text"" MaxLen=""10"">
        <Desc>10 symbols for payment name of type 4</Desc>
      </Res>
      <Res Name=""ExchangeRate"" Value="""" Type=""Decimal_with_format"" MaxLen=""10"" Format=""0000.00000"">
        <Desc>10 symbols for exchange rate of payment type 11 in format: ####.#####</Desc>
      </Res>
      <ResFormatRaw><![CDATA[<NamePaym0[10]> <;> <NamePaym1[10]> <;> <NamePaym2[10]> <;> <NamePaym3[10]> <;> <Currency[10]><;><ExchangeRate[10]>]]></ResFormatRaw>
    </Response>
  </Command>
  <Command Name=""ReadPLUbarcode"" CmdByte=""0x6B"">
    <FPOperation>Provides information about the barcode of the specified article.</FPOperation>
    <Args>
      <Arg Name=""PLUNum"" Value="""" Type=""Decimal_with_format"" MaxLen=""5"" Format=""00000"">
        <Desc>5 symbols for article number with leading zeroes in format: #####</Desc>
      </Arg>
      <Arg Name=""Option"" Value=""3"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <ArgsFormatRaw><![CDATA[ <PLUNum[5]> <;> <Option['3']> ]]></ArgsFormatRaw>
    </Args>
    <Response ACK=""false"">
      <Res Name=""PLUNum"" Value="""" Type=""Decimal_with_format"" MaxLen=""5"" Format=""00000"">
        <Desc>5 symbols for article number with leading zeroes in format #####</Desc>
      </Res>
      <Res Name=""Option"" Value=""3"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Res Name=""Barcode"" Value="""" Type=""Text"" MaxLen=""13"">
        <Desc>13 symbols for article barcode</Desc>
      </Res>
      <ResFormatRaw><![CDATA[<PLUNum[5]> <;> <Option['3']> <;> <Barcode[13]>]]></ResFormatRaw>
    </Response>
  </Command>
  <Command Name=""ReadPLUgeneral"" CmdByte=""0x6B"">
    <FPOperation>Provides information for internal PLU DB</FPOperation>
    <Args>
      <Arg Name=""PLUNum"" Value="""" Type=""Decimal_with_format"" MaxLen=""5"" Format=""00000"">
        <Desc>5 symbols for article number with leading zeroes in format: #####</Desc>
      </Arg>
      <Arg Name=""Option"" Value=""1"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <ArgsFormatRaw><![CDATA[ <PLUNum[5]><;><Option ['1']> ]]></ArgsFormatRaw>
    </Args>
    <Response ACK=""false"">
      <Res Name=""PLUNum"" Value="""" Type=""Decimal_with_format"" MaxLen=""5"" Format=""00000"">
        <Desc>5 symbols for article number with leading zeroes in format #####</Desc>
      </Res>
      <Res Name=""Option"" Value=""1"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Res Name=""PLUName"" Value="""" Type=""Text"" MaxLen=""32"">
        <Desc>32 symbols for article name</Desc>
      </Res>
      <Res Name=""Price"" Value="""" Type=""Text"" MaxLen=""11"">
        <Desc>11 symbols for article price</Desc>
      </Res>
      <Res Name=""OptionPrice"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""Free price is disable valid only programmed price"" Value=""0"" />
          <Option Name=""Free price is enable"" Value=""1"" />
          <Option Name=""Limited price"" Value=""2"" />
        </Options>
        <Desc>1 symbol for price flag with next value: 
 - '0'- Free price is disable valid only programmed price 
 - '1'- Free price is enable 
 - '2'- Limited price</Desc>
      </Res>
      <Res Name=""BelongToDepNumber"" Value="""" Type=""Decimal_plus_80h"" MaxLen=""2"">
        <Desc>BelongToDepNumber + 80h, 1 symbol for PLU department 
attachment= 0x80 … 0x93</Desc>
      </Res>
      <Res Name=""AvailableQuantity"" Value="""" Type=""Decimal"" MaxLen=""11"">
        <Desc>Up to11 symbols for quantity in stock</Desc>
      </Res>
      <Res Name=""Barcode"" Value="""" Type=""Text"" MaxLen=""13"">
        <Desc>13 symbols for barcode</Desc>
      </Res>
      <Res Name=""TurnoverAmount"" Value="""" Type=""Text"" MaxLen=""11"">
        <Desc>Up to 11 symbols for PLU accumulated turnover</Desc>
      </Res>
      <Res Name=""SoldQuantity"" Value="""" Type=""Decimal"" MaxLen=""11"">
        <Desc>Up to 11 symbols for Sales quantity of the article</Desc>
      </Res>
      <Res Name=""TurnoverStorno"" Value="""" Type=""Decimal"" MaxLen=""11"">
        <Desc>Up to 11 symbols for Storno turnover by this article</Desc>
      </Res>
      <Res Name=""StornoQuantity"" Value="""" Type=""Decimal"" MaxLen=""11"">
        <Desc>Up to 11 symbols for accumulated storno quantiy</Desc>
      </Res>
      <Res Name=""LastZReportNumber"" Value="""" Type=""Text"" MaxLen=""5"">
        <Desc>Up to 5 symbols for the number of the last article report with zeroing</Desc>
      </Res>
      <Res Name=""LastZReportDate"" Value="""" Type=""DateTime"" MaxLen=""10"" Format=""dd-MM-yyyy HH:mm"">
        <Desc>16 symbols for the date and time of the last article report with 
zeroing in format DD-MM-YYYY HH:MM</Desc>
      </Res>
      <ResFormatRaw><![CDATA[<PLUNum[5]> <;> <Option['1']> <;> <PLUName[32]> <;> <Price[11]> <;> <OptionPrice[1]> <;> < BelongToDepNumber [1]> <;> <AvailableQuantity[1..11]> <;> <Barcode[13]> <;> <TurnoverAmount[11]> <;> <SoldQuantity[1..11]> <;> <TurnoverStorno[1..11]> <;> <StornoQuantity[1..11]> <;> <LastZReportNumber[5]> <;> <LastZReportDate ""DD-MM-YYYY HH:MM"">]]></ResFormatRaw>
    </Response>
  </Command>
  <Command Name=""ReadPLUprice"" CmdByte=""0x6B"">
    <FPOperation>Provides information about the price and price type of the specified article.</FPOperation>
    <Args>
      <Arg Name=""PLUNum"" Value="""" Type=""Decimal_with_format"" MaxLen=""5"" Format=""00000"">
        <Desc>5 symbols for article number with leading zeroes in format: #####</Desc>
      </Arg>
      <Arg Name=""Option"" Value=""4"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <ArgsFormatRaw><![CDATA[ <PLUNum[5]> <;> <Option['4']> ]]></ArgsFormatRaw>
    </Args>
    <Response ACK=""false"">
      <Res Name=""PLUNum"" Value="""" Type=""Decimal_with_format"" MaxLen=""5"" Format=""00000"">
        <Desc>5 symbols for article number with leading zeroes in format #####</Desc>
      </Res>
      <Res Name=""Option"" Value=""4"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Res Name=""Price"" Value="""" Type=""Decimal"" MaxLen=""10"">
        <Desc>Up to 10 symbols for article price</Desc>
      </Res>
      <Res Name=""OptionPrice"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""Free price is disable valid only programmed price"" Value=""0"" />
          <Option Name=""Free price is enable"" Value=""1"" />
          <Option Name=""Limited price"" Value=""2"" />
        </Options>
        <Desc>1 symbol for price flag with next value: 
 - '0'- Free price is disable valid only programmed price 
 - '1'- Free price is enable 
 - '2'- Limited price</Desc>
      </Res>
      <ResFormatRaw><![CDATA[<PLUNum[5]> <;> <Option['4']> <;> <Price[1..10]> <;> <OptionPrice[1]>]]></ResFormatRaw>
    </Response>
  </Command>
  <Command Name=""ReadPLUqty"" CmdByte=""0x6B"">
    <FPOperation>Provides information about the quantity registers of the specified article.</FPOperation>
    <Args>
      <Arg Name=""PLUNum"" Value="""" Type=""Decimal_with_format"" MaxLen=""5"" Format=""00000"">
        <Desc>5 symbols for article number with leading zeroes in format: #####</Desc>
      </Arg>
      <Arg Name=""Option"" Value=""2"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <ArgsFormatRaw><![CDATA[ <PLUNum[5]> <;> <Option['2']> ]]></ArgsFormatRaw>
    </Args>
    <Response ACK=""false"">
      <Res Name=""PLUNum"" Value="""" Type=""Decimal_with_format"" MaxLen=""5"" Format=""00000"">
        <Desc>5 symbols for article number with leading zeroes in format #####</Desc>
      </Res>
      <Res Name=""Option"" Value=""2"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Res Name=""AvailableQuantity"" Value="""" Type=""Decimal"" MaxLen=""11"">
        <Desc>Up to11 symbols for quantity in stock</Desc>
      </Res>
      <Res Name=""OptionQuantityType"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""Availability of PLU stock is not monitored"" Value=""0"" />
          <Option Name=""Disable negative quantity"" Value=""1"" />
          <Option Name=""Enable negative quantity"" Value=""2"" />
        </Options>
        <Desc>1 symbol for Quantity flag with next value:  
- '0'- Availability of PLU stock is not monitored  
- '1'- Disable negative quantity  
- '2'- Enable negative quantity</Desc>
      </Res>
      <ResFormatRaw><![CDATA[<PLUNum[5]> <;> <Option['2']> <;> <AvailableQuantity[1..11]> <;> <OptionQuantityType[1]>]]></ResFormatRaw>
    </Response>
  </Command>
  <Command Name=""ReadRegistrationInfo"" CmdByte=""0x61"">
    <FPOperation>Provides information about the owner's numbers</FPOperation>
    <Response ACK=""false"">
      <Res Name=""IDNum"" Value="""" Type=""Text"" MaxLen=""13"">
        <Desc>(ID number) 13 symbols owner's ID number</Desc>
      </Res>
      <Res Name=""RegistrationDate"" Value="""" Type=""DateTime"" MaxLen=""10"" Format=""dd-MM-yyyy HH:mm"">
        <Desc>In format DD-MM-YYYY HH:MM</Desc>
      </Res>
      <ResFormatRaw><![CDATA[<IDNum[13]> <;> <RegistrationDate ""DD-MM-YYYY HH:MM"" >]]></ResFormatRaw>
    </Response>
  </Command>
  <Command Name=""ReadSerialAndFiscalNums"" CmdByte=""0x60"">
    <FPOperation>Provides information about the manufacturing number of the fiscal device and FM number.</FPOperation>
    <Response ACK=""false"">
      <Res Name=""SerialNumber"" Value="""" Type=""Decimal"" MaxLen=""11"">
        <Desc>1..11 symbols for individual number of the fiscal device</Desc>
      </Res>
      <Res Name=""FMNumber"" Value="""" Type=""Decimal"" MaxLen=""11"">
        <Desc>1..11 symbols for individual number of the fiscal memory</Desc>
      </Res>
      <ResFormatRaw><![CDATA[<SerialNumber[1..11]> <;> <FMNumber[1..11]>]]></ResFormatRaw>
    </Response>
  </Command>
  <Command Name=""ReadStatus"" CmdByte=""0x20"">
    <FPOperation>Provides detailed 7-byte information about the current status of the fiscal printer.</FPOperation>
    <Response ACK=""false"">
      <Res Name=""FM_Read_only"" Value="""" Type=""Status"" Byte=""0"" Bit=""0"">
        <Desc>FM Read only</Desc>
      </Res>
      <Res Name=""Power_down_in_opened_fiscal_receipt"" Value="""" Type=""Status"" Byte=""0"" Bit=""1"">
        <Desc>Power down in opened fiscal receipt</Desc>
      </Res>
      <Res Name=""Printer_not_ready_overheat"" Value="""" Type=""Status"" Byte=""0"" Bit=""2"">
        <Desc>Printer not ready - overheat</Desc>
      </Res>
      <Res Name=""DateTime_not_set"" Value="""" Type=""Status"" Byte=""0"" Bit=""3"">
        <Desc>DateTime not set</Desc>
      </Res>
      <Res Name=""DateTime_wrong"" Value="""" Type=""Status"" Byte=""0"" Bit=""4"">
        <Desc>DateTime wrong</Desc>
      </Res>
      <Res Name=""RAM_reset"" Value="""" Type=""Status"" Byte=""0"" Bit=""5"">
        <Desc>RAM reset</Desc>
      </Res>
      <Res Name=""Hardware_clock_error"" Value="""" Type=""Status"" Byte=""0"" Bit=""6"">
        <Desc>Hardware clock error</Desc>
      </Res>
      <Res Name=""Printer_not_ready_no_paper"" Value="""" Type=""Status"" Byte=""1"" Bit=""0"">
        <Desc>Printer not ready - no paper</Desc>
      </Res>
      <Res Name=""Reports_registers_Overflow"" Value="""" Type=""Status"" Byte=""1"" Bit=""1"">
        <Desc>Reports registers Overflow</Desc>
      </Res>
      <Res Name=""Customer_report_is_not_zeroed"" Value="""" Type=""Status"" Byte=""1"" Bit=""2"">
        <Desc>Customer report is not zeroed</Desc>
      </Res>
      <Res Name=""Daily_report_is_not_zeroed"" Value="""" Type=""Status"" Byte=""1"" Bit=""3"">
        <Desc>Daily report is not zeroed</Desc>
      </Res>
      <Res Name=""Article_report_is_not_zeroed"" Value="""" Type=""Status"" Byte=""1"" Bit=""4"">
        <Desc>Article report is not zeroed</Desc>
      </Res>
      <Res Name=""Operator_report_is_not_zeroed"" Value="""" Type=""Status"" Byte=""1"" Bit=""5"">
        <Desc>Operator report is not zeroed</Desc>
      </Res>
      <Res Name=""Duplicate_printed"" Value="""" Type=""Status"" Byte=""1"" Bit=""6"">
        <Desc>Duplicate printed</Desc>
      </Res>
      <Res Name=""Opened_Non_fiscal_Receipt"" Value="""" Type=""Status"" Byte=""2"" Bit=""0"">
        <Desc>Opened Non-fiscal Receipt</Desc>
      </Res>
      <Res Name=""Opened_Fiscal_Receipt"" Value="""" Type=""Status"" Byte=""2"" Bit=""1"">
        <Desc>Opened Fiscal Receipt</Desc>
      </Res>
      <Res Name=""Opened_Fiscal_Detailed_Receipt"" Value="""" Type=""Status"" Byte=""2"" Bit=""2"">
        <Desc>Opened Fiscal Detailed Receipt</Desc>
      </Res>
      <Res Name=""Opened_Fiscal_Receipt_with_VAT"" Value="""" Type=""Status"" Byte=""2"" Bit=""3"">
        <Desc>Opened Fiscal Receipt with VAT</Desc>
      </Res>
      <Res Name=""Opened_Invoice_Fiscal_Receipt"" Value="""" Type=""Status"" Byte=""2"" Bit=""4"">
        <Desc>Opened Invoice Fiscal Receipt</Desc>
      </Res>
      <Res Name=""SD_card_near_full"" Value="""" Type=""Status"" Byte=""2"" Bit=""5"">
        <Desc>SD card near full</Desc>
      </Res>
      <Res Name=""SD_card_full"" Value="""" Type=""Status"" Byte=""2"" Bit=""6"">
        <Desc>SD card full</Desc>
      </Res>
      <Res Name=""No_FM_module"" Value="""" Type=""Status"" Byte=""3"" Bit=""0"">
        <Desc>No FM module</Desc>
      </Res>
      <Res Name=""FM_error"" Value="""" Type=""Status"" Byte=""3"" Bit=""1"">
        <Desc>FM error</Desc>
      </Res>
      <Res Name=""FM_full"" Value="""" Type=""Status"" Byte=""3"" Bit=""2"">
        <Desc>FM full</Desc>
      </Res>
      <Res Name=""FM_near_full"" Value="""" Type=""Status"" Byte=""3"" Bit=""3"">
        <Desc>FM near full</Desc>
      </Res>
      <Res Name=""Decimal_point"" Value="""" Type=""Status"" Byte=""3"" Bit=""4"">
        <Desc>Decimal point (1=fract, 0=whole)</Desc>
      </Res>
      <Res Name=""FM_fiscalized"" Value="""" Type=""Status"" Byte=""3"" Bit=""5"">
        <Desc>FM fiscalized</Desc>
      </Res>
      <Res Name=""FM_produced"" Value="""" Type=""Status"" Byte=""3"" Bit=""6"">
        <Desc>FM produced</Desc>
      </Res>
      <Res Name=""Printer_automatic_cutting"" Value="""" Type=""Status"" Byte=""4"" Bit=""0"">
        <Desc>Printer: automatic cutting</Desc>
      </Res>
      <Res Name=""External_display_transparent_display"" Value="""" Type=""Status"" Byte=""4"" Bit=""1"">
        <Desc>External display: transparent display</Desc>
      </Res>
      <Res Name=""Drawer_automatic_opening"" Value="""" Type=""Status"" Byte=""4"" Bit=""4"">
        <Desc>Drawer: automatic opening</Desc>
      </Res>
      <Res Name=""Customer_logo_included_in_the_receipt"" Value="""" Type=""Status"" Byte=""4"" Bit=""5"">
        <Desc>Customer logo included in the receipt</Desc>
      </Res>
      <Res Name=""Wrong_SIM_card"" Value="""" Type=""Status"" Byte=""5"" Bit=""0"">
        <Desc>Wrong SIM card</Desc>
      </Res>
      <Res Name=""Wrong_SD_card"" Value="""" Type=""Status"" Byte=""5"" Bit=""5"">
        <Desc>Wrong SD card</Desc>
      </Res>
      <Res Name=""Device_deregistered"" Value="""" Type=""Status"" Byte=""5"" Bit=""6"">
        <Desc>Device deregistered</Desc>
      </Res>
      <Res Name=""No_SIM_card"" Value="""" Type=""Status"" Byte=""6"" Bit=""0"">
        <Desc>No SIM card</Desc>
      </Res>
      <Res Name=""No_GPRS_MODEM"" Value="""" Type=""Status"" Byte=""6"" Bit=""1"">
        <Desc>No GPRS MODEM</Desc>
      </Res>
      <Res Name=""No_mobile_operator"" Value="""" Type=""Status"" Byte=""6"" Bit=""2"">
        <Desc>No mobile operator</Desc>
      </Res>
      <Res Name=""No_GPRS_service"" Value="""" Type=""Status"" Byte=""6"" Bit=""3"">
        <Desc>No GPRS service</Desc>
      </Res>
      <Res Name=""Near_end_of_paper"" Value="""" Type=""Status"" Byte=""6"" Bit=""4"">
        <Desc>Near end of paper</Desc>
      </Res>
      <ResFormatRaw><![CDATA[<StatusBytes[7]>]]></ResFormatRaw>
    </Response>
  </Command>
  <Command Name=""ReadTotalFiscalSums"" CmdByte=""0x6E"">
    <FPOperation>Provides information about the total fiscal accumulative sums from sales and storno</FPOperation>
    <Args>
      <Arg Name="""" Value=""7"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <ArgsFormatRaw><![CDATA[ <'7'> ]]></ArgsFormatRaw>
    </Args>
    <Response ACK=""false"">
      <Res Name="""" Value=""7"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Res Name=""SumSalesTurnover"" Value="""" Type=""Decimal"" MaxLen=""14"">
        <Desc>Up to 14 symbols for total grand sum of sales turnover from fiscal 
registration</Desc>
      </Res>
      <Res Name=""SumStornoTurnover"" Value="""" Type=""Decimal"" MaxLen=""14"">
        <Desc>Up to 14 symbols for total sum of Storno turnover from fiscal registration</Desc>
      </Res>
      <Res Name=""SumSalesVAT"" Value="""" Type=""Decimal"" MaxLen=""14"">
        <Desc>Up to 14 symbols for total VAT sum of sales from fiscal registration</Desc>
      </Res>
      <Res Name=""SumStornoVAT"" Value="""" Type=""Decimal"" MaxLen=""14"">
        <Desc>Up to 14 symbols for total VAT sum of Storno from fiscal registration</Desc>
      </Res>
      <ResFormatRaw><![CDATA[<'7'> <;> < SumSalesTurnover [1..14]> <;> < SumStornoTurnover [1..14]> <;> <SumSalesVAT[1..14]> <;> <SumStornoVAT[1..14]> <;>]]></ResFormatRaw>
    </Response>
  </Command>
  <Command Name=""ReadVATrates"" CmdByte=""0x62"">
    <FPOperation>Provides information about the current VAT rates which are the last values stored into the FM.</FPOperation>
    <Response ACK=""false"">
      <Res Name=""VATrateA"" Value="""" Type=""Decimal_with_format"" MaxLen=""6"" Format=""00.00%"">
        <Desc>6 symbols for VAT rate of VAT Class A in format ##.##%</Desc>
      </Res>
      <Res Name=""VATrateB"" Value="""" Type=""Decimal_with_format"" MaxLen=""6"" Format=""00.00%"">
        <Desc>6 symbols for VAT rate of VAT Class B in format ##.##%</Desc>
      </Res>
      <Res Name=""VATrateC"" Value="""" Type=""Decimal_with_format"" MaxLen=""6"" Format=""00.00%"">
        <Desc>6 symbols for VAT rate of VAT Class C in format ##.##%</Desc>
      </Res>
      <Res Name=""VATrateD"" Value="""" Type=""Decimal_with_format"" MaxLen=""6"" Format=""00.00%"">
        <Desc>6 symbols for VAT rate of VAT Class D in format ##.##%</Desc>
      </Res>
      <ResFormatRaw><![CDATA[<VATrateA[2..6]> <;> <VATrateB[2..6]> <;> <VATrateC[2..6]> <;> <VATrateD[2..6]>]]></ResFormatRaw>
    </Response>
  </Command>
  <Command Name=""ReadVersion"" CmdByte=""0x21"">
    <FPOperation>Provides information about the device model and firmware version.</FPOperation>
    <Response ACK=""false"">
      <Res Name=""OptionDeviceType"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""ECR"" Value=""1"" />
          <Option Name=""FD"" Value=""2"" />
        </Options>
        <Desc>(Device Type)1 symbol with values: 
 - '1'- ECR 
 - '2' - FD</Desc>
      </Res>
      <Res Name=""Model"" Value="""" Type=""Decimal"" MaxLen=""50"">
        <Desc>Up to 50 symbols for Model name</Desc>
      </Res>
      <Res Name=""Version"" Value="""" Type=""Decimal"" MaxLen=""20"">
        <Desc>Up to 20 symbols for Version name and Check sum</Desc>
      </Res>
      <ResFormatRaw><![CDATA[<OptionDeviceType[1]><;><Model[1..50]> <;> <Version[1..20]>]]></ResFormatRaw>
    </Response>
  </Command>
  <Command Name=""ReceivedOnAccount_PaidOut"" CmdByte=""0x3B"">
    <FPOperation>Registers cash received on account or paid out.</FPOperation>
    <Args>
      <Arg Name=""OperNum"" Value="""" Type=""Decimal"" MaxLen=""2"">
        <Desc>Symbol from 1 to 20 corresponding to the operator's number</Desc>
      </Arg>
      <Arg Name=""OperPass"" Value="""" Type=""Text"" MaxLen=""4"">
        <Desc>4 symbols for operator's password</Desc>
      </Arg>
      <Arg Name=""reserved"" Value=""0"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Arg Name=""Amount"" Value="""" Type=""Decimal"" MaxLen=""10"">
        <Desc>1 to 10 symbols for the amount lodged/withdrawn</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <OperNum[1..2]> <;> <OperPass[4]> <;> <reserved['0']> <;> <Amount[1..10]> ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""SellPLUfromDep"" CmdByte=""0x34"">
    <FPOperation>Register the sell (for correction use minus sign in the price field) of department.</FPOperation>
    <Args>
      <Arg Name=""NamePLU"" Value="""" Type=""Text"" MaxLen=""36"">
        <Desc>36 symbols for name of sale. 34 symbols are printed on paper. 
Symbo 0x7C '|' is new line separator.</Desc>
      </Arg>
      <Arg Name=""DepNum"" Value="""" Type=""Decimal_plus_80h"" MaxLen=""2"">
        <Desc>1 symbol for article department 
attachment, formed in the following manner: DepNum[HEX] + 80h example: 
Dep01 = 81h, Dep02 = 82h … Dep19 = 93h</Desc>
      </Arg>
      <Arg Name=""Price"" Value="""" Type=""Decimal"" MaxLen=""10"">
        <Desc>Up to 10 symbols for article's price. Use minus sign '-' for correction</Desc>
      </Arg>
      <Arg Name=""Reserved"" Value=""0"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Arg Name=""Quantity"" Value="""" Type=""Decimal"" MaxLen=""10"">
        <Desc>Up to 10 symbols for article's quantity sold</Desc>
        <Meta MinLen=""1"" Compulsory=""false"" ValIndicatingPresence=""*"" />
      </Arg>
      <Arg Name=""DiscAddP"" Value="""" Type=""Decimal"" MaxLen=""7"">
        <Desc>Up to 7 for percentage of discount/addition. Use minus 
sign '-' for discount</Desc>
        <Meta MinLen=""1"" Compulsory=""false"" ValIndicatingPresence="","" />
      </Arg>
      <Arg Name=""DiscAddV"" Value="""" Type=""Decimal"" MaxLen=""8"">
        <Desc>Up to 8 symbols for percentage of discount/addition. 
Use minus sign '-' for discount</Desc>
        <Meta MinLen=""1"" Compulsory=""false"" ValIndicatingPresence="":"" />
      </Arg>
      <ArgsFormatRaw><![CDATA[ <NamePLU[36]> <;> <DepNum[1..2]> <;> <Price[1..10]> <;> <Reserved['0']> {<'*'> <Quantity[1..10]>} {<','> <DiscAddP[1..7]>} {<':'> <DiscAddV[1..8]>} ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""SellPLUFromFD"" CmdByte=""0x32"">
    <FPOperation>Register the sell or correction with specified quantity of article from the internal FD database.</FPOperation>
    <Args>
      <Arg Name=""PLUNum"" Value="""" Type=""Decimal_with_format"" MaxLen=""5"" Format=""00000"">
        <Desc>5 symbols for PLU number of FD's database in format #####</Desc>
      </Arg>
      <Arg Name=""Price"" Value="""" Type=""Decimal"" MaxLen=""8"">
        <Desc>Up to 10 symbols for sale price</Desc>
        <Meta MinLen=""1"" Compulsory=""false"" ValIndicatingPresence=""$"" />
      </Arg>
      <Arg Name=""Quantity"" Value="""" Type=""Decimal"" MaxLen=""10"">
        <Desc>Up to 10 symbols for article's quantity sold</Desc>
        <Meta MinLen=""1"" Compulsory=""false"" ValIndicatingPresence=""*"" />
      </Arg>
      <Arg Name=""DiscAddP"" Value="""" Type=""Decimal"" MaxLen=""7"">
        <Desc>Up to 7 for percentage of discount/addition. Use minus 
sign '-' for discount</Desc>
        <Meta MinLen=""1"" Compulsory=""false"" ValIndicatingPresence="","" />
      </Arg>
      <Arg Name=""DiscAddV"" Value="""" Type=""Decimal"" MaxLen=""8"">
        <Desc>Up to 8 symbolsfor percentage of discount/addition. 
Use minus sign '-' for discount</Desc>
        <Meta MinLen=""1"" Compulsory=""false"" ValIndicatingPresence="":"" />
      </Arg>
      <ArgsFormatRaw><![CDATA[<PLUNum[5]> {<'$'> <Price[1..8]>} {<'*'> <Quantity[1..10]>} {<','> <DiscAddP[1..7]>} {<':'> <DiscAddV[1..8]>} ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""SellPLUwithSpecifiedVAT"" CmdByte=""0x31"">
    <FPOperation>Register the sell (for correction use minus sign in the price field) of article with specified name, price, quantity, VAT class and/or discount/addition on the transaction.</FPOperation>
    <Args>
      <Arg Name=""NamePLU"" Value="""" Type=""Text"" MaxLen=""36"">
        <Desc>36 symbols for article's name</Desc>
      </Arg>
      <Arg Name=""OptionVATClass"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""VAT Class A"" Value=""A"" />
          <Option Name=""VAT Class B"" Value=""B"" />
          <Option Name=""VAT Class C"" Value=""C"" />
          <Option Name=""VAT Class D"" Value=""D"" />
        </Options>
        <Desc>1 character for VAT class: 
 - 'A' - VAT Class A 
 - 'B' - VAT Class B 
 - 'C' - VAT Class C 
 - 'D' - VAT Class D</Desc>
      </Arg>
      <Arg Name=""Price"" Value="""" Type=""Decimal"" MaxLen=""10"">
        <Desc>Up to 10 symbols for article's price. Use minus sign '-' for correction</Desc>
      </Arg>
      <Arg Name=""Reserved"" Value=""0"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Arg Name=""Quantity"" Value="""" Type=""Decimal"" MaxLen=""10"">
        <Desc>Up to 10 symbols for quantity</Desc>
        <Meta MinLen=""1"" Compulsory=""false"" ValIndicatingPresence=""*"" />
      </Arg>
      <Arg Name=""DiscAddP"" Value="""" Type=""Decimal"" MaxLen=""7"">
        <Desc>Up to 7 symbols for percentage of discount/addition. 
Use minus sign '-' for discount</Desc>
        <Meta MinLen=""1"" Compulsory=""false"" ValIndicatingPresence="","" />
      </Arg>
      <Arg Name=""DiscAddV"" Value="""" Type=""Decimal"" MaxLen=""8"">
        <Desc>Up to 8 symbols for value of discount/addition. 
Use minus sign '-' for discount</Desc>
        <Meta MinLen=""1"" Compulsory=""false"" ValIndicatingPresence="":"" />
      </Arg>
      <ArgsFormatRaw><![CDATA[ <NamePLU[36]> <;> <OptionVATClass[1]> <;> <Price[1..10]><;> <Reserved['0']> {<'*'> <Quantity[1..10]>} {<','> <DiscAddP[1..7]>} {<':'> <DiscAddV[1..8]>} ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""SetActiveLogo"" CmdByte=""0x23"">
    <FPOperation>Stores in the memory the graphic file under stated number. Prints information about loaded in the printer graphic files.</FPOperation>
    <Args>
      <Arg Name=""LogoNumber"" Value="""" Type=""Text"" MaxLen=""1"">
        <Desc>1 character value from '0' to '9' or '?'. The number sets the active logo 
number, and the '?' invokes only printing of information</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <LogoNumber[1]>  ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""SetDateTime"" CmdByte=""0x48"">
    <FPOperation>Sets the date and time and prints the current values using the RECEIPT printer.</FPOperation>
    <Args>
      <Arg Name=""DateTime"" Value="""" Type=""DateTime"" MaxLen=""10"" Format=""dd-MM-yy HH:mm:ss"">
        <Desc>Date Time parameter in format: DD-MM-YY [Space] HH:MM:SS</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <DateTime ""DD-MM-YY HH:MM:SS""> ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""SetFiscalNumbers"" CmdByte=""0x41"">
    <FPOperation>Stores the VAT and Fiscal Memory number into the operative memory.</FPOperation>
    <Args>
      <Arg Name=""Password"" Value="""" Type=""Text"" MaxLen=""6"">
        <Desc>6-symbols string 
 '1' One symbol for option</Desc>
      </Arg>
      <Arg Name="""" Value=""1"" Type=""OptionHardcoded"" MaxLen=""1"" />
      <Arg Name=""IDNum"" Value="""" Type=""Text"" MaxLen=""13"">
        <Desc>13 symbols owner's ID number</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <Password[6]> <;> <'1'> <;> <IDNum[13]> ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""SetSerialNum"" CmdByte=""0x40"">
    <FPOperation>Stores the Manufacturing number into the operative memory.</FPOperation>
    <Args>
      <Arg Name=""Password"" Value="""" Type=""Text"" MaxLen=""6"">
        <Desc>6-symbols string</Desc>
      </Arg>
      <Arg Name=""SerialNum"" Value="""" Type=""Text"" MaxLen=""6"">
        <Desc>6 symbol Manufacturing number</Desc>
      </Arg>
      <Arg Name=""FiscalCode"" Value="""" Type=""Text"" MaxLen=""6"">
        <Desc>6 symbols for fiscal code</Desc>
      </Arg>
      <ArgsFormatRaw><![CDATA[ <Password[6]> <;> <SerialNum[6]><;><FiscalCode[6]> ]]></ArgsFormatRaw>
    </Args>
  </Command>
  <Command Name=""Subtotal"" CmdByte=""0x33"">
    <FPOperation>Calculate the subtotal amount with printing and display visualization options. Provide information about values of the calculated amounts. If a percent or value discount/addition has been specified the subtotal and the discount/addition value will be printed regardless the parameter for printing.</FPOperation>
    <Args>
      <Arg Name=""OptionPrinting"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""No"" Value=""0"" />
          <Option Name=""Yes"" Value=""1"" />
        </Options>
        <Desc>1 symbol with value: 
 - '1' - Yes 
 - '0' - No</Desc>
      </Arg>
      <Arg Name=""OptionDisplay"" Value="""" Type=""Option"" MaxLen=""1"">
        <Options>
          <Option Name=""No"" Value=""0"" />
          <Option Name=""Yes"" Value=""1"" />
        </Options>
        <Desc>1 symbol with value: 
 - '1' - Yes 
 - '0' - No</Desc>
      </Arg>
      <Arg Name=""DiscAddV"" Value="""" Type=""Decimal"" MaxLen=""8"">
        <Desc>Up to 8 symbols for the value of the 
discount/addition. Use minus sign '-' for discount</Desc>
        <Meta MinLen=""1"" Compulsory=""false"" ValIndicatingPresence="":"" />
      </Arg>
      <Arg Name=""DiscAddP"" Value="""" Type=""Decimal"" MaxLen=""7"">
        <Desc>Up to 7 symbols for the percentage value of the 
discount/addition. Use minus sign '-' for discount</Desc>
        <Meta MinLen=""1"" Compulsory=""false"" ValIndicatingPresence="","" />
      </Arg>
      <ArgsFormatRaw><![CDATA[ <OptionPrinting[1]> <;> <OptionDisplay[1]> {<':'> <DiscAddV[1..8]>} {<','> <DiscAddP[1..7]>} ]]></ArgsFormatRaw>
    </Args>
    <Response ACK=""false"">
      <Res Name=""SubtotalValue"" Value="""" Type=""Decimal"" MaxLen=""10"">
        <Desc>Up to 10 symbols for the value of the subtotal amount</Desc>
      </Res>
      <ResFormatRaw><![CDATA[<SubtotalValue[1..10]>]]></ResFormatRaw>
    </Response>
  </Command>
</Defs>";
        #endregion
    }

    public enum OptionNonFiscalPrintType
    {
        Postponed_Printing = '1',
        Step_by_step_printing = '0'
    }

    public enum OptionReceiptType
    {
        Sale = '1',
        Storno = '0'
    }

    public enum OptionPrintType
    {
        Postponed_printing = '2',
        Step_by_step_printing = '0'
    }

    public enum OptionPaymentType
    {
        Currency = '4',
        Payment_0 = '0',
        Payment_1 = '1',
        Payment_2 = '2',
        Payment_3 = '3'
    }

    public enum OptionChange
    {
        With_Change = '0',
        Without_Change = '1'
    }

    public enum OptionChangeType
    {
        Change_In_Cash = '0',
        Change_In_Currency = '2',
        Same_As_The_payment = '1'
    }

    public enum OptionZeroing
    {
        Without_zeroing = 'X',
        Zeroing = 'Z'
    }


    public enum OptionVATClass
    {
        VAT_Class_A = 'A',
        VAT_Class_B = 'B',
        VAT_Class_C = 'C',
        VAT_Class_D = 'D'
    }

    public enum OptionDepPrice
    {
        Free_price_disabled = '0',
        Free_price_disabled_for_single_transaction = '4',
        Free_price_enabled = '1',
        Free_price_enabled_for_single_transaction = '5',
        Limited_price = '2',
        Limited_price_for_single_transaction = '6'
    }

    public enum OptionFooterLine
    {
        /// <summary>
        /// F1 - 12614
        /// </summary>
        Footer_1 = 12614,
        /// <summary>
        /// F2 - 12870
        /// </summary>
        Footer_2 = 12870,
        /// <summary>
        /// F3 - 13126
        /// </summary>
        Footer_3 = 13126
    }

    public enum OptionHeaderLine
    {
        Header_1 = '1',
        Header_2 = '2',
        Header_3 = '3',
        Header_4 = '4',
        Header_5 = '5',
        Header_6 = '6',
        Header_7 = '7',
        Header_8 = '8'
    }

    public enum OptionPrintLogo
    {
        No = '0',
        Yes = '1'
    }

    public enum OptionAutoOpenDrawer
    {
        No = '0',
        Yes = '1'
    }

    public enum OptionAutoCut
    {
        No = '0',
        Yes = '1'
    }

    public enum OptionExternalDispManagement
    {
        Auto = '0',
        Manuel = '1'
    }

    public enum OptionEnableCurrency
    {
        No = '0',
        Yes = '1'
    }

    public enum OptionWorkOperatorCount
    {
        More = '0',
        One = '1'
    }

    public enum OptionPrintLanguage
    {
        English = '1',
        Georgian = '0'
    }

    public enum OptionPrice
    {
        Free_price_is_disable_valid_only_programmed_price = '0',
        Free_price_is_enable = '1',
        Limited_price = '2'
    }

    public enum OptionQuantityType
    {
        Availability_of_PLU_stock_is_not_monitored = '0',
        Disable_negative_quantity = '1',
        Enable_negative_quantity = '2'
    }

    public enum OptionIsReceiptOpened
    {
        No = '0',
        Yes = '1'
    }

    public enum OptionInitiatedPayment
    {
        initiated_payment = '1',
        not_initiated_payment = '0'
    }

    public enum OptionFinalizedPayment
    {
        finalized_payment = '1',
        not_finalized_payment = '0'
    }

    public enum OptionPowerDownInReceipt
    {
        No = '0',
        Yes = '1'
    }

    public enum OptionDeviceType
    {
        ECR = '1',
        FD = '2'
    }

    public enum OptionPrinting
    {
        No = '0',
        Yes = '1'
    }

    public enum OptionDisplay
    {
        No = '0',
        Yes = '1'
    }

    public class CurrentRecInfoRes
    {
        /// <summary>
        ///1 symbol with value: 
        ///  - '0' - No 
        ///  - '1' - Yes
        /// </summary>
        public OptionIsReceiptOpened OptionIsReceiptOpened { get; set; }

        /// <summary>
        ///One symbol with value: 
        ///  - '1' - Sale 
        ///  - '0' - Storno
        /// </summary>
        public OptionReceiptType OptionReceiptType { get; set; }

        /// <summary>
        ///3 symbols for number of sales
        /// </summary>
        public string SalesNumber { get; set; }

        /// <summary>
        ///1..11 symbols for subtotal from imported goods by VAT groups
        /// </summary>
        public decimal ImpSTVATGrA { get; set; }

        /// <summary>
        ///1..11 symbols for subtotal from imported goods by VAT groups
        /// </summary>
        public decimal ImpSTVATGrB { get; set; }

        /// <summary>
        ///1..11 symbols for subtotal from imported goods by VAT groups
        /// </summary>
        public decimal ImpSTVATGrC { get; set; }

        /// <summary>
        ///1..11 symbols for subtotal from imported goods by VAT groups
        /// </summary>
        public decimal ImpSTVATGrD { get; set; }

        /// <summary>
        ///1 symbol with value: 
        ///  - '1' - initiated payment 
        ///  - '0' - not initiated payment
        /// </summary>
        public OptionInitiatedPayment OptionInitiatedPayment { get; set; }

        /// <summary>
        ///1 symbol with value: 
        ///  - '1' - finalized payment 
        ///  - '0' - not finalized payment
        /// </summary>
        public OptionFinalizedPayment OptionFinalizedPayment { get; set; }

        /// <summary>
        ///1 symbol with value: 
        /// - '0' - No 
        /// - '1' - Yes
        /// </summary>
        public OptionPowerDownInReceipt OptionPowerDownInReceipt { get; set; }

        /// <summary>
        ///1..11 symbols the amount of the due change in the stated 
        /// payment type
        /// </summary>
        public string ChangeAmount { get; set; }

        /// <summary>
        ///1 symbols with value: 
        ///  - '0' - Change In Cash 
        ///  - '1' - Same As The payment 
        ///  - '2' - Change In Currency
        /// </summary>
        public OptionChangeType OptionChangeType { get; set; }
    }

    public class DailyCountersRes
    {
        /// <summary>
        ///5 symbols for total number of fiscal receipts
        /// </summary>
        public decimal TotalReceipts { get; set; }

        /// <summary>
        ///5 symbols for total number of Storno receipts
        /// </summary>
        public decimal TotalStorno { get; set; }

        /// <summary>
        ///Up to 5 symbols for number of the last FM report
        /// </summary>
        public decimal NumLastFMBlock { get; set; }

        /// <summary>
        ///Up to 5 symbols for number of EJ
        /// </summary>
        public decimal NumEJ { get; set; }

        /// <summary>
        ///16 symbols for date and time of the last block storage in FM in format 
        /// "DD-MM-YYYY HH:MM"
        /// </summary>
        public DateTime DateTime { get; set; }
    }

    public class DailyCountersByOperatorRes
    {
        /// <summary>
        ///Symbols from 1 to 20 corresponding to operator's number
        /// </summary>
        public decimal OperNum { get; set; }

        /// <summary>
        ///Up to 5 symbols for number of the work operators
        /// </summary>
        public decimal WorkOperatorsCounter { get; set; }

        /// <summary>
        ///16 symbols for date and time of the last operator's report in 
        /// format DD-MM-YYYY HH:MM
        /// </summary>
        public DateTime LastOperatorReportDateTime { get; set; }
    }

    public class DailyGeneralRegistersByOperatorRes
    {
        /// <summary>
        ///Symbols from 1 to 20 corresponding to operator's number
        /// </summary>
        public decimal OperNum { get; set; }

        /// <summary>
        ///1..5 symbols for daily number of fiscal receipts
        /// </summary>
        public decimal FiscalReceipt { get; set; }

        /// <summary>
        ///1..5 symbols for daily number of Storno receipts
        /// </summary>
        public decimal StornoReceipt { get; set; }

        /// <summary>
        ///Up to 1..5 symbols for number of discounts
        /// </summary>
        public string DiscountsNum { get; set; }

        /// <summary>
        ///Up to 1..11 symbols for accumulated amount of discounts
        /// </summary>
        public string DiscountsAmount { get; set; }

        /// <summary>
        ///Up to 1..5 symbols for number of additions
        /// </summary>
        public string AdditionsNum { get; set; }

        /// <summary>
        ///Up to 1..11 symbols for accumulated amount of additions
        /// </summary>
        public string AdditionsAmount { get; set; }
    }

    public class DailyPORes
    {
        /// <summary>
        ///1...11 symbols for PO amount by type of payment
        /// </summary>
        public string AmountPayment { get; set; }

        /// <summary>
        ///1..5 symbols for the total number of operations
        /// </summary>
        public decimal NumPO { get; set; }
    }

    public class DailyPObyOperatorRes
    {
        /// <summary>
        ///Symbols from 1 to 20 corresponding to operator's number
        /// </summary>
        public decimal OperNum { get; set; }

        /// <summary>
        ///Up to 1..11 symbols for the PO by type of payment
        /// </summary>
        public string AmountPO_Payments { get; set; }

        /// <summary>
        ///5 symbols for the total number of operations
        /// </summary>
        public string NumPO { get; set; }
    }

    public class DailyRARes
    {
        /// <summary>
        ///1..11 symbols for RA amounts
        /// </summary>
        public decimal AmountPayment { get; set; }

        /// <summary>
        ///1..5 symbols for the total number of operations
        /// </summary>
        public decimal NumRA { get; set; }
    }

    public class DailyRAbyOperatorRes
    {
        /// <summary>
        ///Symbols from 1 to 20 corresponding to operator's number
        /// </summary>
        public string OperNum { get; set; }

        /// <summary>
        ///Up to 1..11 symbols for the RA by type of payment
        /// </summary>
        public string AmountRA_Payments { get; set; }

        /// <summary>
        ///5 symbols for the total number of operations
        /// </summary>
        public string NumRA { get; set; }
    }

    public class DailyRecAmountsRes
    {
        /// <summary>
        ///1..11 symbols for amount received from sales or storno change by cash
        /// </summary>
        public decimal AmountPaymentCash { get; set; }

        /// <summary>
        ///1..11 symbols for amount received from sales or storno change by others 
        /// payment
        /// </summary>
        public decimal AmountPaymentOthers { get; set; }
    }

    public class DailyReceivedSalesAmountsByOperatorRes
    {
        /// <summary>
        ///Symbols from 1 to 20 corresponding to operator's number
        /// </summary>
        public decimal OperNum { get; set; }

        /// <summary>
        ///1..11 symbols for amount received from sales or Storno change by 
        /// cash
        /// </summary>
        public decimal AmountPayment { get; set; }

        /// <summary>
        ///1..11 symbols for amount received from sales or Storno change by 
        /// others payment
        /// </summary>
        public decimal AmountPaymentOthers { get; set; }
    }

    public class DailyReturnedRes
    {
        /// <summary>
        ///1..11 symbols for amount received from sales or Storno change by 
        /// cash
        /// </summary>
        public decimal AmountPayment { get; set; }

        /// <summary>
        ///1..11 symbols for amount received from sales or Storno change by 
        /// others payment
        /// </summary>
        public decimal AmountPaymentOthers { get; set; }
    }

    public class DailyReturnedAmountsRes
    {
        /// <summary>
        ///Symbols from 1 to 20 corresponding to operator's number
        /// </summary>
        public decimal OperNum { get; set; }

        /// <summary>
        ///1..11 symbols for amount received from sales or Storno change by 
        /// cash
        /// </summary>
        public string AmountPayment { get; set; }

        /// <summary>
        ///1..11 symbols for amount received from sales or Storno change by 
        /// others payment
        /// </summary>
        public string AmountPaymentOthers { get; set; }
    }

    public class DailySaleAndStornoAmountsByVATRes
    {
        /// <summary>
        ///11 symbols for the amount accumulated from sales by VAT group
        /// </summary>
        public string SaleAmountVATGrA { get; set; }

        /// <summary>
        ///11 symbols for the amount accumulated from sales by VAT group
        /// </summary>
        public string SaleAmountVATGrB { get; set; }

        /// <summary>
        ///11 symbols for the amount accumulated from sales by VAT group
        /// </summary>
        public string SaleAmountVATGrC { get; set; }

        /// <summary>
        ///11 symbols for the amount accumulated from sales by VAT group
        /// </summary>
        public string SaleAmountVATGrD { get; set; }

        /// <summary>
        ///11 symbols for the amount accumulated from storno by VAT group
        /// </summary>
        public string StornoAmountVATGrA { get; set; }

        /// <summary>
        ///11 symbols for the amount accumulated from storno by VAT group
        /// </summary>
        public string StornoAmountVATGrB { get; set; }

        /// <summary>
        ///11 symbols for the amount accumulated from storno by VAT group
        /// </summary>
        public string StornoAmountVATGrC { get; set; }

        /// <summary>
        ///11 symbols for the amount accumulated from storno by VAT group
        /// </summary>
        public string StornoAmountVATGrD { get; set; }
    }

    public class DepRegisterRes
    {
        /// <summary>
        ///2 symbols for department number in format: ##
        /// </summary>
        public decimal DepNum { get; set; }

        /// <summary>
        ///32 symbols for department name
        /// </summary>
        public string DepName { get; set; }

        /// <summary>
        ///1 symbol for article's VAT Class with optional values: 
        ///  - 'A' - VAT Class A 
        ///  - 'B' - VAT Class B 
        ///  - 'C' - VAT Class C 
        ///  - 'D' - VAT Class D
        /// </summary>
        public OptionVATClass OptionVATClass { get; set; }

        /// <summary>
        ///1..11 symbols for Department price
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        ///1 symbol for Department flags with next value: 
        ///  - '0' - Free price disabled  
        ///  - '1' - Free price enabled  
        ///  - '2' - Limited price 
        ///  - '4' - Free price disabled for single transaction 
        ///  - '5' - Free price enabled for single transaction 
        ///  - '6' - Limited price for single transaction
        /// </summary>
        public OptionDepPrice OptionDepPrice { get; set; }

        /// <summary>
        ///Up to 11 symbols for accumulated turnover of the article
        /// </summary>
        public decimal Turnover { get; set; }

        /// <summary>
        ///Up to 11 symbols for sold quantity of the department
        /// </summary>
        public decimal SoldQuantity { get; set; }

        /// <summary>
        ///1..11 symbols for Storno turnover by this department
        /// </summary>
        public decimal TurnoverStorno { get; set; }

        /// <summary>
        ///1..11 symbols for Storno qty
        /// </summary>
        public decimal SoldQtyStorno { get; set; }

        /// <summary>
        ///Up to 5 symbols for the number of last Z Report
        /// </summary>
        public decimal LastZReportNumber { get; set; }

        /// <summary>
        ///16 symbols for date and hour on last Z Report in format  
        /// "DD-MM-YYYY HH:MM"
        /// </summary>
        public DateTime LastZReportDate { get; set; }
    }

    public class FooterRes
    {
        /// <summary>
        ///(Line Number)1 symbol with value: 
        ///  - 'F1' - Footer 1 
        ///  - 'F2' - Footer 2 
        ///  - 'F3' - Footer 3
        /// </summary>
        public OptionFooterLine OptionFooterLine { get; set; }

        /// <summary>
        ///LineLength symbols for footer line
        /// </summary>
        public string FooterText { get; set; }
    }

    public class GeneralDailyRegistersRes
    {
        /// <summary>
        ///1..5 symbols for daily number of fiscal receipts
        /// </summary>
        public decimal FiscalReceipt { get; set; }

        /// <summary>
        ///1..5 symbols for daily number of Storno receipts
        /// </summary>
        public decimal StornoReceipt { get; set; }

        /// <summary>
        ///Up to 1..5 symbols for number of discounts
        /// </summary>
        public string DiscountsNum { get; set; }

        /// <summary>
        ///Up to 1..11 symbols for accumulated amount of discounts
        /// </summary>
        public string DiscountsAmount { get; set; }

        /// <summary>
        ///Up to 1..5 symbols for number of additions
        /// </summary>
        public string AdditionsNum { get; set; }

        /// <summary>
        ///Up to 1..11 symbols for accumulated amount of additions
        /// </summary>
        public string AdditionsAmount { get; set; }
    }

    public class HeaderRes
    {
        /// <summary>
        ///(Line Number) 1 symbol with value: 
        ///  - '1' - Header 1 
        ///  - '2' - Header 2 
        ///  - '3' - Header 3 
        ///  - '4' - Header 4 
        ///  - '5' - Header 5 
        ///  - '6' - Header 6 
        ///  - '7' - Header 7 
        ///  - '8' - Header 8
        /// </summary>
        public OptionHeaderLine OptionHeaderLine { get; set; }

        /// <summary>
        ///TextLength symbols for header lines
        /// </summary>
        public string HeaderText { get; set; }
    }

    public class LastDailyReportDateRes
    {
        /// <summary>
        ///10 symbols for last Z-report date in DD-MM-YYYY format
        /// </summary>
        public DateTime LastZDailyReportDate { get; set; }

        /// <summary>
        ///4 symbols for the number of the last daily report in format ####
        /// </summary>
        public decimal NumLastZDailyReport { get; set; }

        /// <summary>
        ///4 symbols for the number of the lastRAM reset in format ####
        /// </summary>
        public decimal NumLastRAMReset { get; set; }

        /// <summary>
        ///10 symbols for last Z-report date in DD-MM-YYYY HH:MM format
        /// </summary>
        public DateTime LastServerSession { get; set; }
    }

    public class LastReceiptNumRes
    {
        /// <summary>
        ///1..4 symbols in format #### for the number of last issued fiscal receipt
        /// </summary>
        public decimal LastReceiptNum { get; set; }

        /// <summary>
        ///1..4 symbols in format #### for the number of last issued Storno receipt
        /// </summary>
        public decimal LastStornoNum { get; set; }
    }

    public class OperatorNamePasswordRes
    {
        /// <summary>
        ///Symbol from 1 to 20 corresponding to the number of operator
        /// </summary>
        public decimal Number { get; set; }

        /// <summary>
        ///20 symbols for operator's name
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///4 symbols for operator's password
        /// </summary>
        public string Password { get; set; }
    }

    public class ParametersRes
    {
        /// <summary>
        ///(POS Number) 4 symbols for number of POS in format ####
        /// </summary>
        public decimal POSNum { get; set; }

        /// <summary>
        ///(Print Logo) 1 symbol of value: 
        ///  - '1' - Yes 
        ///  - '0' - No
        /// </summary>
        public OptionPrintLogo OptionPrintLogo { get; set; }

        /// <summary>
        ///(Auto Open Drawer) 1 symbol of value: 
        ///  - '1' - Yes 
        ///  - '0' - No
        /// </summary>
        public OptionAutoOpenDrawer OptionAutoOpenDrawer { get; set; }

        /// <summary>
        ///(Auto Cut) 1 symbol of value: 
        ///  - '1' - Yes 
        ///  - '0' - No
        /// </summary>
        public OptionAutoCut OptionAutoCut { get; set; }

        /// <summary>
        ///(External Display Management) 1 symbol of value: 
        ///  - '1' - Manuel 
        ///  - '0' - Auto
        /// </summary>
        public OptionExternalDispManagement OptionExternalDispManagement { get; set; }

        /// <summary>
        ///1 symbol reserved
        /// </summary>
        public string Reserved { get; set; }

        /// <summary>
        ///(Enable Currency) 1 symbol of value: 
        ///  - '1' - Yes 
        ///  - '0' - No
        /// </summary>
        public OptionEnableCurrency OptionEnableCurrency { get; set; }

        /// <summary>
        ///(One Operator) 1 symbol of value: 
        ///  - '1' - One 
        ///  - '0' - More
        /// </summary>
        public OptionWorkOperatorCount OptionWorkOperatorCount { get; set; }

        /// <summary>
        ///(Language selection, FP only) 1 symbol of value: 
        /// - '1' - English  
        /// - '0' - Georgian
        /// </summary>
        public OptionPrintLanguage OptionPrintLanguage { get; set; }

        /// <summary>
        ///(Sale Price Limit) 1 to 7 symbols for price limit of transaction
        /// </summary>
        public decimal SalePriceLimit { get; set; }
    }

    public class PaymentsRes
    {
        /// <summary>
        ///10 symbols for payment name of type 0
        /// </summary>
        public string NamePaym0 { get; set; }

        /// <summary>
        ///10 symbols for payment name of type 1
        /// </summary>
        public string NamePaym1 { get; set; }

        /// <summary>
        ///10 symbols for payment name of type 2
        /// </summary>
        public string NamePaym2 { get; set; }

        /// <summary>
        ///10 symbols for payment name of type 3
        /// </summary>
        public string NamePaym3 { get; set; }

        /// <summary>
        ///10 symbols for payment name of type 4
        /// </summary>
        public string Currency { get; set; }

        /// <summary>
        ///10 symbols for exchange rate of payment type 11 in format: ####.#####
        /// </summary>
        public decimal ExchangeRate { get; set; }
    }

    public class PLUbarcodeRes
    {
        /// <summary>
        ///5 symbols for article number with leading zeroes in format #####
        /// </summary>
        public decimal PLUNum { get; set; }

        /// <summary>
        ///13 symbols for article barcode
        /// </summary>
        public string Barcode { get; set; }
    }

    public class PLUgeneralRes
    {
        /// <summary>
        ///5 symbols for article number with leading zeroes in format #####
        /// </summary>
        public decimal PLUNum { get; set; }

        /// <summary>
        ///32 symbols for article name
        /// </summary>
        public string PLUName { get; set; }

        /// <summary>
        ///11 symbols for article price
        /// </summary>
        public string Price { get; set; }

        /// <summary>
        ///1 symbol for price flag with next value: 
        ///  - '0'- Free price is disable valid only programmed price 
        ///  - '1'- Free price is enable 
        ///  - '2'- Limited price
        /// </summary>
        public OptionPrice OptionPrice { get; set; }

        /// <summary>
        ///BelongToDepNumber + 80h, 1 symbol for PLU department 
        /// attachment= 0x80 … 0x93
        /// </summary>
        public int BelongToDepNumber { get; set; }

        /// <summary>
        ///Up to11 symbols for quantity in stock
        /// </summary>
        public decimal AvailableQuantity { get; set; }

        /// <summary>
        ///13 symbols for barcode
        /// </summary>
        public string Barcode { get; set; }

        /// <summary>
        ///Up to 11 symbols for PLU accumulated turnover
        /// </summary>
        public string TurnoverAmount { get; set; }

        /// <summary>
        ///Up to 11 symbols for Sales quantity of the article
        /// </summary>
        public decimal SoldQuantity { get; set; }

        /// <summary>
        ///Up to 11 symbols for Storno turnover by this article
        /// </summary>
        public decimal TurnoverStorno { get; set; }

        /// <summary>
        ///Up to 11 symbols for accumulated storno quantiy
        /// </summary>
        public decimal StornoQuantity { get; set; }

        /// <summary>
        ///Up to 5 symbols for the number of the last article report with zeroing
        /// </summary>
        public string LastZReportNumber { get; set; }

        /// <summary>
        ///16 symbols for the date and time of the last article report with 
        /// zeroing in format DD-MM-YYYY HH:MM
        /// </summary>
        public DateTime LastZReportDate { get; set; }
    }

    public class PLUpriceRes
    {
        /// <summary>
        ///5 symbols for article number with leading zeroes in format #####
        /// </summary>
        public decimal PLUNum { get; set; }

        /// <summary>
        ///Up to 10 symbols for article price
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        ///1 symbol for price flag with next value: 
        ///  - '0'- Free price is disable valid only programmed price 
        ///  - '1'- Free price is enable 
        ///  - '2'- Limited price
        /// </summary>
        public OptionPrice OptionPrice { get; set; }
    }

    public class PLUqtyRes
    {
        /// <summary>
        ///5 symbols for article number with leading zeroes in format #####
        /// </summary>
        public decimal PLUNum { get; set; }

        /// <summary>
        ///Up to11 symbols for quantity in stock
        /// </summary>
        public decimal AvailableQuantity { get; set; }

        /// <summary>
        ///1 symbol for Quantity flag with next value:  
        /// - '0'- Availability of PLU stock is not monitored  
        /// - '1'- Disable negative quantity  
        /// - '2'- Enable negative quantity
        /// </summary>
        public OptionQuantityType OptionQuantityType { get; set; }
    }

    public class RegistrationInfoRes
    {
        /// <summary>
        ///(ID number) 13 symbols owner's ID number
        /// </summary>
        public string IDNum { get; set; }

        /// <summary>
        ///In format DD-MM-YYYY HH:MM
        /// </summary>
        public DateTime RegistrationDate { get; set; }
    }

    public class SerialAndFiscalNumsRes
    {
        /// <summary>
        ///1..11 symbols for individual number of the fiscal device
        /// </summary>
        public decimal SerialNumber { get; set; }

        /// <summary>
        ///1..11 symbols for individual number of the fiscal memory
        /// </summary>
        public decimal FMNumber { get; set; }
    }

    public class StatusRes
    {
        /// <summary>
        ///FM Read only
        /// </summary>
        public bool FM_Read_only { get; set; }

        /// <summary>
        ///Power down in opened fiscal receipt
        /// </summary>
        public bool Power_down_in_opened_fiscal_receipt { get; set; }

        /// <summary>
        ///Printer not ready - overheat
        /// </summary>
        public bool Printer_not_ready_overheat { get; set; }

        /// <summary>
        ///DateTime not set
        /// </summary>
        public bool DateTime_not_set { get; set; }

        /// <summary>
        ///DateTime wrong
        /// </summary>
        public bool DateTime_wrong { get; set; }

        /// <summary>
        ///RAM reset
        /// </summary>
        public bool RAM_reset { get; set; }

        /// <summary>
        ///Hardware clock error
        /// </summary>
        public bool Hardware_clock_error { get; set; }

        /// <summary>
        ///Printer not ready - no paper
        /// </summary>
        public bool Printer_not_ready_no_paper { get; set; }

        /// <summary>
        ///Reports registers Overflow
        /// </summary>
        public bool Reports_registers_Overflow { get; set; }

        /// <summary>
        ///Customer report is not zeroed
        /// </summary>
        public bool Customer_report_is_not_zeroed { get; set; }

        /// <summary>
        ///Daily report is not zeroed
        /// </summary>
        public bool Daily_report_is_not_zeroed { get; set; }

        /// <summary>
        ///Article report is not zeroed
        /// </summary>
        public bool Article_report_is_not_zeroed { get; set; }

        /// <summary>
        ///Operator report is not zeroed
        /// </summary>
        public bool Operator_report_is_not_zeroed { get; set; }

        /// <summary>
        ///Duplicate printed
        /// </summary>
        public bool Duplicate_printed { get; set; }

        /// <summary>
        ///Opened Non-fiscal Receipt
        /// </summary>
        public bool Opened_Non_fiscal_Receipt { get; set; }

        /// <summary>
        ///Opened Fiscal Receipt
        /// </summary>
        public bool Opened_Fiscal_Receipt { get; set; }

        /// <summary>
        ///Opened Fiscal Detailed Receipt
        /// </summary>
        public bool Opened_Fiscal_Detailed_Receipt { get; set; }

        /// <summary>
        ///Opened Fiscal Receipt with VAT
        /// </summary>
        public bool Opened_Fiscal_Receipt_with_VAT { get; set; }

        /// <summary>
        ///Opened Invoice Fiscal Receipt
        /// </summary>
        public bool Opened_Invoice_Fiscal_Receipt { get; set; }

        /// <summary>
        ///SD card near full
        /// </summary>
        public bool SD_card_near_full { get; set; }

        /// <summary>
        ///SD card full
        /// </summary>
        public bool SD_card_full { get; set; }

        /// <summary>
        ///No FM module
        /// </summary>
        public bool No_FM_module { get; set; }

        /// <summary>
        ///FM error
        /// </summary>
        public bool FM_error { get; set; }

        /// <summary>
        ///FM full
        /// </summary>
        public bool FM_full { get; set; }

        /// <summary>
        ///FM near full
        /// </summary>
        public bool FM_near_full { get; set; }

        /// <summary>
        ///Decimal point (1=fract, 0=whole)
        /// </summary>
        public bool Decimal_point { get; set; }

        /// <summary>
        ///FM fiscalized
        /// </summary>
        public bool FM_fiscalized { get; set; }

        /// <summary>
        ///FM produced
        /// </summary>
        public bool FM_produced { get; set; }

        /// <summary>
        ///Printer: automatic cutting
        /// </summary>
        public bool Printer_automatic_cutting { get; set; }

        /// <summary>
        ///External display: transparent display
        /// </summary>
        public bool External_display_transparent_display { get; set; }

        /// <summary>
        ///Drawer: automatic opening
        /// </summary>
        public bool Drawer_automatic_opening { get; set; }

        /// <summary>
        ///Customer logo included in the receipt
        /// </summary>
        public bool Customer_logo_included_in_the_receipt { get; set; }

        /// <summary>
        ///Wrong SIM card
        /// </summary>
        public bool Wrong_SIM_card { get; set; }

        /// <summary>
        ///Wrong SD card
        /// </summary>
        public bool Wrong_SD_card { get; set; }

        /// <summary>
        ///Device deregistered
        /// </summary>
        public bool Device_deregistered { get; set; }

        /// <summary>
        ///No SIM card
        /// </summary>
        public bool No_SIM_card { get; set; }

        /// <summary>
        ///No GPRS MODEM
        /// </summary>
        public bool No_GPRS_MODEM { get; set; }

        /// <summary>
        ///No mobile operator
        /// </summary>
        public bool No_mobile_operator { get; set; }

        /// <summary>
        ///No GPRS service
        /// </summary>
        public bool No_GPRS_service { get; set; }

        /// <summary>
        ///Near end of paper
        /// </summary>
        public bool Near_end_of_paper { get; set; }
    }

    public class TotalFiscalSumsRes
    {
        /// <summary>
        ///Up to 14 symbols for total grand sum of sales turnover from fiscal 
        /// registration
        /// </summary>
        public decimal SumSalesTurnover { get; set; }

        /// <summary>
        ///Up to 14 symbols for total sum of Storno turnover from fiscal registration
        /// </summary>
        public decimal SumStornoTurnover { get; set; }

        /// <summary>
        ///Up to 14 symbols for total VAT sum of sales from fiscal registration
        /// </summary>
        public decimal SumSalesVAT { get; set; }

        /// <summary>
        ///Up to 14 symbols for total VAT sum of Storno from fiscal registration
        /// </summary>
        public decimal SumStornoVAT { get; set; }
    }

    public class VATratesRes
    {
        /// <summary>
        ///6 symbols for VAT rate of VAT Class A in format ##.##%
        /// </summary>
        public decimal VATrateA { get; set; }

        /// <summary>
        ///6 symbols for VAT rate of VAT Class B in format ##.##%
        /// </summary>
        public decimal VATrateB { get; set; }

        /// <summary>
        ///6 symbols for VAT rate of VAT Class C in format ##.##%
        /// </summary>
        public decimal VATrateC { get; set; }

        /// <summary>
        ///6 symbols for VAT rate of VAT Class D in format ##.##%
        /// </summary>
        public decimal VATrateD { get; set; }
    }

    public class VersionRes
    {
        /// <summary>
        ///(Device Type)1 symbol with values: 
        ///  - '1'- ECR 
        ///  - '2' - FD
        /// </summary>
        public OptionDeviceType OptionDeviceType { get; set; }

        /// <summary>
        ///Up to 50 symbols for Model name
        /// </summary>
        public decimal Model { get; set; }

        /// <summary>
        ///Up to 20 symbols for Version name and Check sum
        /// </summary>
        public decimal Version { get; set; }
    }

}
