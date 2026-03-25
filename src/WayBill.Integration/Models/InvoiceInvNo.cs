namespace WayBill.Integration.Models;

/// <summary>
/// Represents an invoice overhead number record for ntos_invoices_inv_nos operations.
/// </summary>
public class InvoiceInvNo
{
    /// <summary>Record ID.</summary>
    public int Id { get; set; }

    /// <summary>Invoice ID.</summary>
    public int InvoiceId { get; set; }

    /// <summary>Overhead document number.</summary>
    public string? OverheadNo { get; set; }

    /// <summary>Overhead document date.</summary>
    public DateTime? OverheadDate { get; set; }
}
