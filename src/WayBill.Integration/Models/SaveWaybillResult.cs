namespace WayBill.Integration.Models;

public class SaveWaybillResult
{
    public int STATUS { get; set; }
    public int ID { get; set; }
    public List<GoodsItemResult> GOODS_LIST { get; set; } = new();
}

public class GoodsItemResult
{
    public int ID { get; set; }
    public int? ERROR { get; set; }
}
