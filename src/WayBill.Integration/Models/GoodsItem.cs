namespace WayBill.Integration.Models;

/// <summary>
/// Represents a goods item in a waybill.
/// </summary>
public class GoodsItem
{
    public int ID { get; set; }
    public string W_NAME { get; set; } = string.Empty;
    public int UNIT_ID { get; set; }
    public string? UNIT_TXT { get; set; }
    public decimal QUANTITY { get; set; }
    public decimal PRICE { get; set; }
    public int STATUS { get; set; } = 1;
    public decimal AMOUNT { get; set; }
    public string? BAR_CODE { get; set; }
    public int A_ID { get; set; }
    public int VAT_TYPE { get; set; }
    public decimal? QUANTITY_EXT { get; set; }
    public string? WOOD_LABEL { get; set; }
    public int? W_ID { get; set; }
    public int? ERROR { get; set; }
}
