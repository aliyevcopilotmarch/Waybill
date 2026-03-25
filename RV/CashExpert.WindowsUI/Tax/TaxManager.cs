using CashExpert.WindowsUI.Configuration;

namespace CashExpert.WindowsUI.Tax
{
    public enum TaxType
    {
        None = 1,
        DProg = 2,
        DP25 = 3,
        ZFP = 4
    }
    public class TaxManager
    {
        static string taxType = GeneralSettings.Get().TaxType;
        public  BaseOperations Operations;
        public TaxManager()
        {
            if(Operations==null)
            {
                if (taxType == TaxType.DP25.ToString())
                {
                    Operations = new DP25Helper();
                }
                else if (taxType == TaxType.DProg.ToString())
                {
                    Operations = new DProgHelper();
                }
                else if (taxType == TaxType.ZFP.ToString())
                {
                    Operations = new FPHelper();
                }
                else
                {
                    Operations = new NoTax();
                }
            }
        }
        

    }
}
