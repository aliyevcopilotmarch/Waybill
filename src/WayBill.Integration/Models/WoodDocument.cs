namespace WayBill.Integration.Models;

public class WoodDocument
{
    public int ID { get; set; }
    public string? DOC_N { get; set; }
    public DateTime? DOC_DATE { get; set; }
    public string? DOC_DESC { get; set; }
    public int STATUS { get; set; } = 1;
}
