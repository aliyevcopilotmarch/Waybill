namespace WayBill.Integration.Models;

public class WaybillSearchFilter
{
    public string? Types { get; set; }
    public string? BuyerTin { get; set; }
    public string? SellerTin { get; set; }
    public string? Statuses { get; set; }
    public string? CarNumber { get; set; }
    public DateTime? BeginDateStart { get; set; }
    public DateTime? BeginDateEnd { get; set; }
    public DateTime? CreateDateStart { get; set; }
    public DateTime? CreateDateEnd { get; set; }
    public string? DriverTin { get; set; }
    public DateTime? DeliveryDateStart { get; set; }
    public DateTime? DeliveryDateEnd { get; set; }
    public decimal? FullAmount { get; set; }
    public string? WaybillNumber { get; set; }
    public DateTime? CloseDateStart { get; set; }
    public DateTime? CloseDateEnd { get; set; }
    public string? SUserIds { get; set; }
    public string? Comment { get; set; }
    public int? IsConfirmed { get; set; }
}
