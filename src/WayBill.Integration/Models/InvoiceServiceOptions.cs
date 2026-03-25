namespace WayBill.Integration.Models;

public class InvoiceServiceOptions
{
    public string BaseUrl { get; set; } = "https://www.revenue.mof.ge/ntosservice/ntosservice.asmx";
    public string ServiceUser { get; set; } = string.Empty;
    public string ServicePassword { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string? AdminUserName { get; set; }
    public string? AdminPassword { get; set; }
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);
}
