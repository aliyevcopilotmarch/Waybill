namespace WayBill.Integration.Models;

public class WaybillListItem
{
    public int ID { get; set; }
    public int TYPE { get; set; }
    public DateTime? CREATE_DATE { get; set; }
    public string? BUYER_TIN { get; set; }
    public string? BUYER_NAME { get; set; }
    public string? START_ADDRESS { get; set; }
    public string? END_ADDRESS { get; set; }
    public string? DRIVER_TIN { get; set; }
    public decimal? TRANSPORT_COAST { get; set; }
    public string? RECEPTION_INFO { get; set; }
    public string? RECEIVER_INFO { get; set; }
    public DateTime? DELIVERY_DATE { get; set; }
    public int STATUS { get; set; }
    public DateTime? ACTIVATE_DATE { get; set; }
    public int? PAR_ID { get; set; }
    public decimal? FULL_AMOUNT { get; set; }
    public string? CAR_NUMBER { get; set; }
    public string? WAYBILL_NUMBER { get; set; }
    public DateTime? CLOSE_DATE { get; set; }
    public int? S_USER_ID { get; set; }
    public DateTime? BEGIN_DATE { get; set; }
    public string? WAYBILL_COMMENT { get; set; }
    public int? BUYER_ST { get; set; }

    // Additional fields for buyer waybills
    public string? SELLER_NAME { get; set; }
    public string? SELLER_TIN { get; set; }
    public int? SELLER_ST { get; set; }

    // Additional field for _ex methods
    public int? IS_CONFIRMED { get; set; }
}
