namespace CashExpert.Core.Domain.Entities
{
    //Created by Tamerlan Rustambeyli, 5/22/2018 11:45:03 AM
    public class ReportConfig
    {
        public string ReportCaption { get; set; }
        public string ReportBottom { get; set; }
        public bool PrintDirectly { get; set; } = true;
        public int LeftPadding { get; set; } = 5;
        public bool PrintBarcode { get; set; } = true;
    }
}
