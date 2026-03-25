namespace WayBill.Integration.Models;

/// <summary>
/// Represents an invoice description/line item for save_invoice_desc / get_invoice_desc.
/// </summary>
public class InvoiceDescItem
{
    /// <summary>Line item ID. Use 0 for new.</summary>
    public int Id { get; set; }

    /// <summary>Parent invoice ID (invois_id).</summary>
    public int InvoiceId { get; set; }

    /// <summary>Goods description.</summary>
    public string Goods { get; set; } = string.Empty;

    /// <summary>Goods unit (g_unit).</summary>
    public string GUnit { get; set; } = string.Empty;

    /// <summary>Goods quantity (g_number).</summary>
    public decimal GNumber { get; set; }

    /// <summary>Full amount (full_amount).</summary>
    public decimal FullAmount { get; set; }

    /// <summary>VAT amount (drg_amount).</summary>
    public decimal DrgAmount { get; set; }

    /// <summary>Excise amount (aqcizi_amount).</summary>
    public decimal AqciziAmount { get; set; }

    /// <summary>Excise code ID (akciz_id).</summary>
    public int AkcizId { get; set; }
}
