namespace CashExpert.Core.Domain.Entities
{
    //Created by Tamerlan Rustambeyli, 5/7/2018 5:41:59 PM
    public class InvoiceConfiguration
    {
        public static InvoiceConfiguration CreateFromSettings(Settings s)
        {
            return new InvoiceConfiguration
            {
                BonusCoefficient = s.BonusCoefficient,
                IntegralBonus = s.IntegralBonus
            };
        }

        public decimal BonusCoefficient { get; set; } = 0;
        public bool IntegralBonus { get; set; } = false;
    }
}
