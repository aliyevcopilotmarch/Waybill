using System.Xml.Linq;
using Microsoft.Extensions.Options;
using WayBill.Integration.Models;

namespace WayBill.Integration;

/// <summary>
/// Georgia Revenue Service (revenue.mof.ge) NTOS Invoice SOAP Web Service Client.
/// Provides methods for all 19 Invoice API operations.
/// </summary>
public sealed class InvoiceServiceClient
{
    private readonly InvoiceSoapClient _soap;

    internal InvoiceServiceClient(InvoiceSoapClient soap)
    {
        _soap = soap;
    }

    public InvoiceServiceClient(HttpClient httpClient, IOptions<InvoiceServiceOptions> options)
    {
        _soap = new InvoiceSoapClient(httpClient, options);
    }

    #region A. Service User Management

    /// <summary>
    /// Gets list of service users. Requires admin credentials.
    /// </summary>
    public async Task<XElement> GetServiceUsersAsync(CancellationToken ct = default)
    {
        var p = _soap.AdminParams();
        return await _soap.SendAsync("get_ser_users", p, ct);
    }

    /// <summary>
    /// Gets service user notes for a given TIN.
    /// </summary>
    public async Task<XElement> GetServiceUserNotesAsync(string tin, CancellationToken ct = default)
    {
        var p = new Dictionary<string, object?>
        {
            ["tin"] = tin
        };
        return await _soap.SendAsync("get_ser_users_notes", p, ct);
    }

    /// <summary>
    /// Checks service user credentials for the NTOS Invoice service.
    /// </summary>
    public async Task<XElement> CheckAsync(CancellationToken ct = default)
    {
        var p = _soap.AuthParamsWithUserId();
        return await _soap.SendAsync("chek", p, ct);
    }

    /// <summary>
    /// Returns the caller's IP address as seen by the server.
    /// </summary>
    public async Task<string> WhatIsMyIpAsync(CancellationToken ct = default)
    {
        var p = new Dictionary<string, object?>();
        var result = await _soap.SendAsync("what_is_my_ip", p, ct);
        return result.Descendants("what_is_my_ipResult").FirstOrDefault()?.Value ?? result.Value;
    }

    #endregion

    #region B. Lookup / Utility Methods

    /// <summary>
    /// Gets TIN from a unique ID (un_id).
    /// </summary>
    public async Task<string> GetTinFromUnIdAsync(int unId, CancellationToken ct = default)
    {
        var p = _soap.AuthParamsWithUserId();
        p["un_id"] = unId.ToString();

        var result = await _soap.SendAsync("get_tin_from_un_id", p, ct);
        return result.Descendants("get_tin_from_un_idResult").FirstOrDefault()?.Value ?? result.Value;
    }

    /// <summary>
    /// Gets unique ID (un_id) from a TIN.
    /// </summary>
    public async Task<string> GetUnIdFromTinAsync(string tin, CancellationToken ct = default)
    {
        var p = _soap.AuthParamsWithUserId();
        p["tin"] = tin;

        var result = await _soap.SendAsync("get_un_id_from_tin", p, ct);
        return result.Descendants("get_un_id_from_tinResult").FirstOrDefault()?.Value ?? result.Value;
    }

    /// <summary>
    /// Gets unique ID (un_id) from a user_id.
    /// </summary>
    public async Task<string> GetUnIdFromUserIdAsync(int userId, CancellationToken ct = default)
    {
        var p = _soap.AuthParams();
        p["user_id"] = userId.ToString();

        var result = await _soap.SendAsync("get_un_id_from_user_id", p, ct);
        return result.Descendants("get_un_id_from_user_idResult").FirstOrDefault()?.Value ?? result.Value;
    }

    #endregion

    #region C. Invoice Management

    /// <summary>
    /// Saves (creates or updates) an invoice. Returns the XML result which typically contains the new invoice ID.
    /// </summary>
    public async Task<XElement> SaveInvoiceAsync(InvoiceModel invoice, CancellationToken ct = default)
    {
        var p = new Dictionary<string, object?>
        {
            ["user_id"] = invoice.InvoiceId == 0 ? _soap.AuthParamsWithUserId()["user_id"] : _soap.AuthParamsWithUserId()["user_id"],
            ["invois_id"] = invoice.InvoiceId.ToString(),
            ["operation_date"] = invoice.OperationDate?.ToString("yyyy-MM-ddTHH:mm:ss.ffff") ?? string.Empty,
            ["seller_un_id"] = invoice.SellerUnId.ToString(),
            ["buyer_un_id"] = invoice.BuyerUnId.ToString(),
            ["overhead_no"] = invoice.OverheadNo ?? string.Empty,
            ["overhead_dt"] = invoice.OverheadDate?.ToString("yyyy-MM-ddTHH:mm:ssZ") ?? string.Empty,
            ["b_s_user_id"] = invoice.BsUserId.ToString(),
            ["su"] = _soap.AuthParams()["su"],
            ["sp"] = _soap.AuthParams()["sp"]
        };

        return await _soap.SendAsync("save_invoice", p, ct);
    }

    /// <summary>
    /// Saves and activates an invoice in one step. Same parameters as SaveInvoice but immediately activates.
    /// </summary>
    public async Task<XElement> SaveInvoiceActivatedAsync(InvoiceModel invoice, CancellationToken ct = default)
    {
        var p = new Dictionary<string, object?>
        {
            ["user_id"] = _soap.AuthParamsWithUserId()["user_id"],
            ["invois_id"] = invoice.InvoiceId.ToString(),
            ["operation_date"] = invoice.OperationDate?.ToString("yyyy-MM-ddTHH:mm:ssZ") ?? string.Empty,
            ["seller_un_id"] = invoice.SellerUnId.ToString(),
            ["buyer_un_id"] = invoice.BuyerUnId.ToString(),
            ["overhead_no"] = invoice.OverheadNo ?? string.Empty,
            ["overhead_dt"] = invoice.OverheadDate?.ToString("yyyy-MM-ddTHH:mm:ssZ") ?? string.Empty,
            ["b_s_user_id"] = invoice.BsUserId.ToString(),
            ["su"] = _soap.AuthParams()["su"],
            ["sp"] = _soap.AuthParams()["sp"]
        };

        return await _soap.SendAsync("save_invoice_a", p, ct);
    }

    /// <summary>
    /// Gets a single invoice by ID.
    /// </summary>
    public async Task<XElement> GetInvoiceAsync(int invoiceId, CancellationToken ct = default)
    {
        var p = _soap.AuthParamsWithUserId();
        p["invois_id"] = invoiceId.ToString();

        return await _soap.SendAsync("get_invoice", p, ct);
    }

    /// <summary>
    /// Changes the status of an invoice.
    /// </summary>
    public async Task<XElement> ChangeInvoiceStatusAsync(int invoiceId, int status, CancellationToken ct = default)
    {
        var p = _soap.AuthParamsWithUserId();
        p["inv_id"] = invoiceId.ToString();
        p["status"] = status.ToString();

        return await _soap.SendAsync("change_invoice_status", p, ct);
    }

    /// <summary>
    /// Creates a corrective invoice (k_invoice). k_type specifies the correction type.
    /// </summary>
    public async Task<XElement> CreateCorrectiveInvoiceAsync(int invoiceId, int kType,
        CancellationToken ct = default)
    {
        var p = _soap.AuthParamsWithUserId();
        p["inv_id"] = invoiceId.ToString();
        p["k_type"] = kType.ToString();

        return await _soap.SendAsync("k_invoice", p, ct);
    }

    #endregion

    #region D. Invoice List Queries

    /// <summary>
    /// Gets seller invoices with filter criteria.
    /// </summary>
    public async Task<XElement> GetSellerInvoicesAsync(InvoiceSearchFilter filter,
        CancellationToken ct = default)
    {
        var p = BuildInvoiceSearchParams(filter);
        return await _soap.SendAsync("get_seller_invoices", p, ct);
    }

    /// <summary>
    /// Gets buyer invoices with filter criteria.
    /// </summary>
    public async Task<XElement> GetBuyerInvoicesAsync(InvoiceSearchFilter filter,
        CancellationToken ct = default)
    {
        var p = BuildInvoiceSearchParams(filter);
        return await _soap.SendAsync("get_buyer_invoices", p, ct);
    }

    #endregion

    #region E. Invoice Description (Line Items)

    /// <summary>
    /// Gets invoice description/line items.
    /// </summary>
    public async Task<XElement> GetInvoiceDescAsync(int invoiceId, CancellationToken ct = default)
    {
        var p = _soap.AuthParamsWithUserId();
        p["invois_id"] = invoiceId.ToString();

        return await _soap.SendAsync("get_invoice_desc", p, ct);
    }

    /// <summary>
    /// Saves an invoice description/line item.
    /// </summary>
    public async Task<XElement> SaveInvoiceDescAsync(InvoiceDescItem item, CancellationToken ct = default)
    {
        var p = new Dictionary<string, object?>
        {
            ["user_id"] = _soap.AuthParamsWithUserId()["user_id"],
            ["id"] = item.Id.ToString(),
            ["su"] = _soap.AuthParams()["su"],
            ["sp"] = _soap.AuthParams()["sp"],
            ["invois_id"] = item.InvoiceId.ToString(),
            ["goods"] = item.Goods,
            ["g_unit"] = item.GUnit,
            ["g_number"] = item.GNumber.ToString(System.Globalization.CultureInfo.InvariantCulture),
            ["full_amount"] = item.FullAmount.ToString(System.Globalization.CultureInfo.InvariantCulture),
            ["drg_amount"] = item.DrgAmount.ToString(System.Globalization.CultureInfo.InvariantCulture),
            ["aqcizi_amount"] = item.AqciziAmount.ToString(System.Globalization.CultureInfo.InvariantCulture),
            ["akciz_id"] = item.AkcizId.ToString()
        };

        return await _soap.SendAsync("save_invoice_desc", p, ct);
    }

    #endregion

    #region F. Invoice Overhead Numbers (inv_nos)

    /// <summary>
    /// Gets overhead numbers linked to an invoice.
    /// </summary>
    public async Task<XElement> GetInvoiceInvNosAsync(int invoiceId, CancellationToken ct = default)
    {
        var p = _soap.AuthParamsWithUserId();
        p["invois_id"] = invoiceId.ToString();

        return await _soap.SendAsync("get_ntos_invoices_inv_nos", p, ct);
    }

    /// <summary>
    /// Saves (links) an overhead number to an invoice.
    /// </summary>
    public async Task<XElement> SaveInvoiceInvNoAsync(int invoiceId, string overheadNo,
        DateTime overheadDate, CancellationToken ct = default)
    {
        var p = new Dictionary<string, object?>
        {
            ["invois_id"] = invoiceId.ToString(),
            ["user_id"] = _soap.AuthParamsWithUserId()["user_id"],
            ["overhead_no"] = overheadNo,
            ["overhead_dt"] = overheadDate.ToString("yyyy-MM-ddTHH:mm:sszzz"),
            ["su"] = _soap.AuthParams()["su"],
            ["sp"] = _soap.AuthParams()["sp"]
        };

        return await _soap.SendAsync("save_ntos_invoices_inv_nos", p, ct);
    }

    /// <summary>
    /// Deletes an overhead number record linked to an invoice.
    /// </summary>
    public async Task<XElement> DeleteInvoiceInvNoAsync(int invoiceId, int recordId,
        CancellationToken ct = default)
    {
        var p = new Dictionary<string, object?>
        {
            ["inv_id"] = invoiceId.ToString(),
            ["user_id"] = _soap.AuthParamsWithUserId()["user_id"],
            ["id"] = recordId.ToString(),
            ["su"] = _soap.AuthParams()["su"],
            ["sp"] = _soap.AuthParams()["sp"]
        };

        return await _soap.SendAsync("delete_ntos_invoices_inv_nos", p, ct);
    }

    #endregion

    #region Private Helpers

    private Dictionary<string, object?> BuildInvoiceSearchParams(InvoiceSearchFilter filter)
    {
        return new Dictionary<string, object?>
        {
            ["user_id"] = _soap.AuthParamsWithUserId()["user_id"],
            ["un_id"] = filter.UnId.ToString(),
            ["s_dt"] = filter.StartDate.ToString("yyyy-MM-ddTHH:mm:ssZ"),
            ["e_dt"] = filter.EndDate.ToString("yyyy-MM-ddTHH:mm:ssZ"),
            ["op_s_dt"] = filter.OperationStartDate ?? string.Empty,
            ["op_e_dt"] = filter.OperationEndDate ?? string.Empty,
            ["invoice_no"] = filter.InvoiceNo ?? string.Empty,
            ["sa_ident_no"] = filter.SaIdentNo ?? string.Empty,
            ["desc"] = filter.Description ?? string.Empty,
            ["doc_mos_nom"] = filter.DocMosNom ?? string.Empty,
            ["su"] = _soap.AuthParams()["su"],
            ["sp"] = _soap.AuthParams()["sp"]
        };
    }

    #endregion
}
