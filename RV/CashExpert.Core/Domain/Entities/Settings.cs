namespace CashExpert.Core.Domain.Entities
{
    //Created by Tamerlan Rustambeyli, 5/7/2018 3:35:27 PM
    public class Settings
    {
        public string[] WeightGoodPrefixes { get; set; } = new string[0];
        public string[] CountGoodPrefixes { get; set; } = new string[0];
        public decimal BonusCoefficient { get; set; } = 0;
        public bool IntegralBonus { get; set; } = false;
    }
}
