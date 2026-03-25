namespace WayBill.Integration.Models;

/// <summary>
/// Represents an NTOS invoice for save_invoice / save_invoice_a operations.
/// </summary>
public class InvoiceModel
{
    /// <summary>Invoice ID (invois_id). Use 0 for new invoice.</summary>
    public int InvoiceId { get; set; }

    /// <summary>Operation date.</summary>
    public DateTime? OperationDate { get; set; }

    /// <summary>Seller unique ID (seller_un_id).</summary>
    public int SellerUnId { get; set; }

    /// <summary>Buyer unique ID (buyer_un_id).</summary>
    public int BuyerUnId { get; set; }

    /// <summary>Overhead document number (overhead_no).</summary>
    public string? OverheadNo { get; set; }

    /// <summary>Overhead document date (overhead_dt).</summary>
    public DateTime? OverheadDate { get; set; }

    /// <summary>Buyer/Seller user ID (b_s_user_id). Use 0 if not applicable.</summary>
    public int BsUserId { get; set; }
}
