namespace WayBill.Integration.Models;

public class WayBillServiceOptions
{
    public string BaseUrl { get; set; } = "https://services.rs.ge/WayBillService/WayBillService.asmx";
    public string ServiceUser { get; set; } = string.Empty;
    public string ServicePassword { get; set; } = string.Empty;
    public string? AdminUserName { get; set; }
    public string? AdminPassword { get; set; }
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);

    /// <summary>
    /// When set, request/response XML will be appended to this file.
    /// </summary>
    public string? LogFilePath { get; set; }
}
