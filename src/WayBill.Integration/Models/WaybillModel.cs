namespace WayBill.Integration.Models;

public class WaybillModel
{
    public int ID { get; set; }
    public int TYPE { get; set; }
    public string? BUYER_TIN { get; set; }
    public int CHEK_BUYER_TIN { get; set; } = 1;
    public string? BUYER_NAME { get; set; }
    public string? START_ADDRESS { get; set; }
    public string? END_ADDRESS { get; set; }
    public string? DRIVER_TIN { get; set; }
    public int CHEK_DRIVER_TIN { get; set; } = 1;
    public string? DRIVER_NAME { get; set; }
    public decimal TRANSPORT_COAST { get; set; }
    public string? TRANSPORTER_TIN { get; set; }
    public string? RECEPTION_INFO { get; set; }
    public string? RECEIVER_INFO { get; set; }
    public DateTime? DELIVERY_DATE { get; set; }
    public int STATUS { get; set; }
    public int SELER_UN_ID { get; set; }
    public int? PAR_ID { get; set; }
    public decimal? FULL_AMOUNT { get; set; }
    public string? CAR_NUMBER { get; set; }
    public string? WAYBILL_NUMBER { get; set; }
    public int? S_USER_ID { get; set; }
    public DateTime? BEGIN_DATE { get; set; }
    public int? TRAN_COST_PAYER { get; set; }
    public int? TRANS_ID { get; set; }
    public string? TRANS_TXT { get; set; }
    public string? COMMENT { get; set; }
    public int? CATEGORY { get; set; }
    public int? IS_MED { get; set; }

    // Read-only fields returned by get_waybill
    public DateTime? CREATE_DATE { get; set; }
    public DateTime? ACTIVATE_DATE { get; set; }
    public DateTime? CLOSE_DATE { get; set; }
    public int? CUST_STATUS { get; set; }
    public string? CUST_NAME { get; set; }

    public List<GoodsItem> GOODS_LIST { get; set; } = new();
    public List<SubWaybill> SUB_WAYBILLS { get; set; } = new();
    public List<WoodDocument> WOOD_DOCS_LIST { get; set; } = new();
}
