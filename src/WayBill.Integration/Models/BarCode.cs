namespace WayBill.Integration.Models;

public class BarCode
{
    public string BAR_CODE { get; set; } = string.Empty;
    public string GOODS_NAME { get; set; } = string.Empty;
    public int UNIT_ID { get; set; }
    public string? UNIT_TXT { get; set; }
    public int A_ID { get; set; }
}
