namespace WayBill.Integration.Models;

/// <summary>
/// Filter parameters for get_seller_invoices / get_buyer_invoices.
/// </summary>
public class InvoiceSearchFilter
{
    /// <summary>Unique identification number (un_id).</summary>
    public int UnId { get; set; }

    /// <summary>Start date filter (s_dt).</summary>
    public DateTime StartDate { get; set; }

    /// <summary>End date filter (e_dt).</summary>
    public DateTime EndDate { get; set; }

    /// <summary>Operation start date in yyyy-MM format (op_s_dt).</summary>
    public string? OperationStartDate { get; set; }

    /// <summary>Operation end date in yyyy-MM format (op_e_dt).</summary>
    public string? OperationEndDate { get; set; }

    /// <summary>Invoice number filter (invoice_no).</summary>
    public string? InvoiceNo { get; set; }

    /// <summary>SA identification number filter (sa_ident_no).</summary>
    public string? SaIdentNo { get; set; }

    /// <summary>Description filter (desc).</summary>
    public string? Description { get; set; }

    /// <summary>Document number filter (doc_mos_nom).</summary>
    public string? DocMosNom { get; set; }
}
