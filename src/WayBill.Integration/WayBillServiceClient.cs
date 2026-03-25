using System.Xml.Linq;
using Microsoft.Extensions.Options;
using WayBill.Integration.Models;

namespace WayBill.Integration;

/// <summary>
/// Georgia Revenue Service (RS.ge) WayBill SOAP Web Service Client.
/// Provides methods for all 39 API operations.
/// </summary>
public sealed class WayBillServiceClient
{
    private readonly SoapClient _soap;

    internal WayBillServiceClient(SoapClient soap)
    {
        _soap = soap;
    }

    public WayBillServiceClient(HttpClient httpClient, IOptions<WayBillServiceOptions> options)
    {
        _soap = new SoapClient(httpClient, options);
    }

    #region A. Service User Management

    /// <summary>
    /// Updates a service user. Requires admin credentials.
    /// </summary>
    public async Task<bool> UpdateServiceUserAsync(string ip, string name, string su, string sp,
        CancellationToken ct = default)
    {
        var p = _soap.AdminParams();
        p["ip"] = ip;
        p["name"] = name;
        p["su"] = su;
        p["sp"] = sp;

        var result = await _soap.SendAsync("update_service_user", p, ct);
        return bool.TryParse(result.Value, out var val) && val;
    }

    /// <summary>
    /// Gets list of service users. Requires admin credentials.
    /// </summary>
    public async Task<List<ServiceUser>> GetServiceUsersAsync(CancellationToken ct = default)
    {
        var p = _soap.AdminParams();
        var result = await _soap.SendAsync("get_service_users", p, ct);

        var list = new List<ServiceUser>();
        var resultNode = result.Descendants("ServiceUsers").FirstOrDefault() ?? result;
        foreach (var el in resultNode.Descendants("ServiceUser"))
        {
            list.Add(new ServiceUser
            {
                ID = XmlSerializer.ParseInt(el, "ID"),
                USER_NAME = XmlSerializer.ParseString(el, "USER_NAME") ?? string.Empty,
                UN_ID = XmlSerializer.ParseInt(el, "UN_ID"),
                IP = XmlSerializer.ParseString(el, "IP"),
                NAME = XmlSerializer.ParseString(el, "NAME")
            });
        }
        return list;
    }

    /// <summary>
    /// Checks service user credentials. Returns UN_ID and S_USER_ID if valid.
    /// </summary>
    public async Task<CheckServiceUserResult> CheckServiceUserAsync(CancellationToken ct = default)
    {
        var p = _soap.AuthParams();
        var result = await _soap.SendAsync("chek_service_user", p, ct);

        // ParseString uses LocalName comparison, so namespace-qualified child elements are found correctly.
        var isValidText = XmlSerializer.ParseString(result, "chek_service_userResult") ?? result.Value;
        var unId = XmlSerializer.ParseNullableInt(result, "un_id");
        var sUserId = XmlSerializer.ParseNullableInt(result, "s_user_id");

        return new CheckServiceUserResult
        {
            IsValid = bool.TryParse(isValidText, out var v) && v,
            UnId = unId ?? 0,
            SUserId = sUserId ?? 0
        };
    }

    #endregion

    #region B. Reference Data / Lookup Methods

    /// <summary>
    /// Gets excise (akciz) codes. Optional text filter.
    /// </summary>
    public async Task<List<AkcizCode>> GetAkcizCodesAsync(string? searchText = null, CancellationToken ct = default)
    {
        var p = _soap.AuthParams();
        if (!string.IsNullOrEmpty(searchText))
            p["s_text"] = searchText;

        var result = await _soap.SendAsync("get_akciz_codes", p, ct);
        var list = new List<AkcizCode>();
        foreach (var el in result.Descendants("AKCIZ_CODE"))
        {
            list.Add(new AkcizCode
            {
                ID = XmlSerializer.ParseInt(el, "ID"),
                TITLE = XmlSerializer.ParseString(el, "TITLE") ?? string.Empty,
                MEASUREMENT = XmlSerializer.ParseString(el, "MEASUREMENT"),
                SAKON_KODI = XmlSerializer.ParseString(el, "SAKON_KODI"),
                AKCIS_GANAKV = XmlSerializer.ParseString(el, "AKCIS_GANAKV")
            });
        }
        return list;
    }

    /// <summary>
    /// Gets waybill types.
    /// </summary>
    public async Task<List<WaybillType>> GetWaybillTypesAsync(CancellationToken ct = default)
    {
        var p = _soap.AuthParams();
        var result = await _soap.SendAsync("get_waybill_types", p, ct);
        var list = new List<WaybillType>();
        foreach (var el in result.Descendants("WAYBILL_TYPE"))
        {
            list.Add(new WaybillType
            {
                ID = XmlSerializer.ParseInt(el, "ID"),
                NAME = XmlSerializer.ParseString(el, "NAME") ?? string.Empty
            });
        }
        return list;
    }

    /// <summary>
    /// Gets measurement units.
    /// </summary>
    public async Task<List<WaybillUnit>> GetWaybillUnitsAsync(CancellationToken ct = default)
    {
        var p = _soap.AuthParams();
        var result = await _soap.SendAsync("get_waybill_units", p, ct);
        var list = new List<WaybillUnit>();
        foreach (var el in result.Descendants("WAYBILL_UNIT"))
        {
            list.Add(new WaybillUnit
            {
                ID = XmlSerializer.ParseInt(el, "ID"),
                NAME = XmlSerializer.ParseString(el, "NAME") ?? string.Empty
            });
        }
        return list;
    }

    /// <summary>
    /// Gets transport types.
    /// </summary>
    public async Task<List<TransportType>> GetTransportTypesAsync(CancellationToken ct = default)
    {
        var p = _soap.AuthParams();
        var result = await _soap.SendAsync("get_trans_types", p, ct);
        var list = new List<TransportType>();
        foreach (var el in result.Descendants("TRANSPORT_TYPE"))
        {
            list.Add(new TransportType
            {
                ID = XmlSerializer.ParseInt(el, "ID"),
                NAME = XmlSerializer.ParseString(el, "NAME") ?? string.Empty
            });
        }
        return list;
    }

    /// <summary>
    /// Gets wood types.
    /// </summary>
    public async Task<List<WoodType>> GetWoodTypesAsync(CancellationToken ct = default)
    {
        var p = _soap.AuthParams();
        var result = await _soap.SendAsync("get_wood_types", p, ct);
        var list = new List<WoodType>();
        foreach (var el in result.Descendants("WOOD_TYPE"))
        {
            list.Add(new WoodType
            {
                ID = XmlSerializer.ParseInt(el, "ID"),
                NAME = XmlSerializer.ParseString(el, "NAME") ?? string.Empty,
                DESCRIPTION = XmlSerializer.ParseString(el, "DESCRIPTION")
            });
        }
        return list;
    }

    /// <summary>
    /// Gets error codes.
    /// </summary>
    public async Task<List<ErrorCode>> GetErrorCodesAsync(CancellationToken ct = default)
    {
        var p = _soap.AuthParams();
        var result = await _soap.SendAsync("get_error_codes", p, ct);
        var list = new List<ErrorCode>();
        foreach (var el in result.Descendants("WAYBILL_TYPE"))
        {
            list.Add(new ErrorCode
            {
                ID = XmlSerializer.ParseInt(el, "ID"),
                TEXT = XmlSerializer.ParseString(el, "TEXT") ?? string.Empty,
                TYPE = XmlSerializer.ParseInt(el, "TYPE")
            });
        }
        return list;
    }

    #endregion

    #region C. Waybill Management

    /// <summary>
    /// Saves a waybill (create or update). Returns result with assigned ID and any item-level errors.
    /// </summary>
    public async Task<SaveWaybillResult> SaveWaybillAsync(WaybillModel waybill, CancellationToken ct = default)
    {
        var p = _soap.AuthParams();
        p["waybill"] = XmlSerializer.BuildWaybillXml(waybill);

        var result = await _soap.SendAsync("save_waybill", p, ct);
        // Use LocalName comparison to handle namespace-qualified response elements.
        var resultNode = result.Descendants()
                             .FirstOrDefault(e => e.Name.LocalName == "RESULT")
                         ?? result;
        return XmlSerializer.ParseSaveWaybillResult(resultNode);
    }

    /// <summary>
    /// Gets a single waybill by ID.
    /// </summary>
    public async Task<WaybillModel> GetWaybillAsync(int waybillId, CancellationToken ct = default)
    {
        var p = _soap.AuthParams();
        p["waybill_id"] = waybillId.ToString();

        var result = await _soap.SendAsync("get_waybill", p, ct);
        var waybillNode = result.Descendants("WAYBILL").FirstOrDefault() ?? result;
        return XmlSerializer.ParseWaybill(waybillNode);
    }

    /// <summary>
    /// Gets seller's waybills with filter criteria.
    /// </summary>
    public async Task<List<WaybillListItem>> GetWaybillsAsync(WaybillSearchFilter filter,
        CancellationToken ct = default)
    {
        var p = _soap.AuthParams();
        AddFilterParams(p, filter, isBuyer: false, isEx: false);

        var result = await _soap.SendAsync("get_waybills", p, ct);
        return ParseWaybillList(result);
    }

    /// <summary>
    /// Gets buyer's incoming waybills with filter criteria.
    /// </summary>
    public async Task<List<WaybillListItem>> GetBuyerWaybillsAsync(WaybillSearchFilter filter,
        CancellationToken ct = default)
    {
        var p = _soap.AuthParams();
        AddFilterParams(p, filter, isBuyer: true, isEx: false);

        var result = await _soap.SendAsync("get_buyer_waybills", p, ct);
        return ParseWaybillList(result);
    }

    /// <summary>
    /// Gets seller's waybills with confirmation status.
    /// </summary>
    public async Task<List<WaybillListItem>> GetWaybillsExAsync(WaybillSearchFilter filter,
        CancellationToken ct = default)
    {
        var p = _soap.AuthParams();
        AddFilterParams(p, filter, isBuyer: false, isEx: true);

        var result = await _soap.SendAsync("get_waybills_ex", p, ct);
        return ParseWaybillList(result);
    }

    /// <summary>
    /// Gets buyer's waybills with confirmation status.
    /// </summary>
    public async Task<List<WaybillListItem>> GetBuyerWaybillsExAsync(WaybillSearchFilter filter,
        CancellationToken ct = default)
    {
        var p = _soap.AuthParams();
        AddFilterParams(p, filter, isBuyer: true, isEx: true);

        var result = await _soap.SendAsync("get_buyer_waybills_ex", p, ct);
        return ParseWaybillList(result);
    }

    /// <summary>
    /// Gets waybills by last update date range (v1). Max 3-day range.
    /// </summary>
    public async Task<List<WaybillListItem>> GetWaybillsV1Async(DateTime lastUpdateDateStart,
        DateTime lastUpdateDateEnd, string? buyerTin = null, CancellationToken ct = default)
    {
        var p = _soap.AuthParams();
        if (!string.IsNullOrEmpty(buyerTin))
            p["buyer_tin"] = buyerTin;
        p["last_update_date_s"] = lastUpdateDateStart.ToString("yyyy-MM-ddTHH:mm:ss");
        p["last_update_date_e"] = lastUpdateDateEnd.ToString("yyyy-MM-ddTHH:mm:ss");

        var result = await _soap.SendAsync("get_waybills_v1", p, ct);
        return ParseWaybillList(result);
    }

    /// <summary>
    /// Activates (sends) a waybill. Returns the assigned waybill number.
    /// </summary>
    public async Task<string> SendWaybillAsync(int waybillId, CancellationToken ct = default)
    {
        var p = _soap.AuthParams();
        p["waybill_id"] = waybillId.ToString();

        var result = await _soap.SendAsync("send_waybill", p, ct);
        return result.Descendants("send_waybillResult").FirstOrDefault()?.Value ?? result.Value;
    }

    /// <summary>
    /// Activates a waybill with a specified begin date. Returns the waybill number.
    /// </summary>
    public async Task<string> SendWaybillWithDateAsync(int waybillId, DateTime beginDate,
        CancellationToken ct = default)
    {
        var p = _soap.AuthParams();
        p["begin_date"] = beginDate.ToString("yyyy-MM-ddTHH:mm:ss");
        p["waybill_id"] = waybillId.ToString();

        var result = await _soap.SendAsync("send_waybill_vd", p, ct);
        return result.Descendants("send_waybill_vdResult").FirstOrDefault()?.Value ?? result.Value;
    }

    /// <summary>
    /// Confirms a waybill (buyer confirmation).
    /// </summary>
    public async Task<bool> ConfirmWaybillAsync(int waybillId, CancellationToken ct = default)
    {
        var p = _soap.AuthParams();
        p["waybill_id"] = waybillId.ToString();

        var result = await _soap.SendAsync("confirm_waybill", p, ct);
        return bool.TryParse(result.Descendants("confirm_waybillResult").FirstOrDefault()?.Value ?? result.Value,
            out var val) && val;
    }

    /// <summary>
    /// Closes a waybill. Returns: 1=success, -1=error, -101=already closed, -100=auth error.
    /// </summary>
    public async Task<int> CloseWaybillAsync(int waybillId, CancellationToken ct = default)
    {
        var p = _soap.AuthParams();
        p["waybill_id"] = waybillId.ToString();

        var result = await _soap.SendAsync("close_waybill", p, ct);
        return int.TryParse(result.Descendants("close_waybillResult").FirstOrDefault()?.Value ?? result.Value,
            out var val) ? val : -1;
    }

    /// <summary>
    /// Closes a waybill with a specific delivery date.
    /// </summary>
    public async Task<int> CloseWaybillWithDateAsync(int waybillId, DateTime deliveryDate,
        CancellationToken ct = default)
    {
        var p = _soap.AuthParams();
        p["delivery_date"] = deliveryDate.ToString("yyyy-MM-ddTHH:mm:ss");
        p["waybill_id"] = waybillId.ToString();

        var result = await _soap.SendAsync("close_waybill_vd", p, ct);
        return int.TryParse(result.Descendants("close_waybill_vdResult").FirstOrDefault()?.Value ?? result.Value,
            out var val) ? val : -1;
    }

    /// <summary>
    /// Deletes a waybill. Returns: 1=success, -1=error, -101=already deleted, -100=auth error.
    /// </summary>
    public async Task<int> DeleteWaybillAsync(int waybillId, CancellationToken ct = default)
    {
        var p = _soap.AuthParams();
        p["waybill_id"] = waybillId.ToString();

        var result = await _soap.SendAsync("del_waybill", p, ct);
        return int.TryParse(result.Descendants("del_waybillResult").FirstOrDefault()?.Value ?? result.Value,
            out var val) ? val : -1;
    }

    /// <summary>
    /// Rejects/refuses a waybill. Returns: 1=success, -1=error, -101=already processed, -100=auth error.
    /// </summary>
    public async Task<int> RefuseWaybillAsync(int waybillId, CancellationToken ct = default)
    {
        var p = _soap.AuthParams();
        p["waybill_id"] = waybillId.ToString();

        var result = await _soap.SendAsync("ref_waybill", p, ct);
        return int.TryParse(result.Descendants("ref_waybillResult").FirstOrDefault()?.Value ?? result.Value,
            out var val) ? val : -1;
    }

    #endregion

    #region D. Transporter Methods

    /// <summary>
    /// Saves transporter info for a waybill.
    /// </summary>
    public async Task<int> SaveWaybillTransporterAsync(int waybillId, string carNumber, string driverTin,
        int checkDriverTin, string driverName, int transId, string? transTxt = null,
        string? receptionInfo = null, string? receiverInfo = null, CancellationToken ct = default)
    {
        var p = _soap.AuthParams();
        p["waybill_id"] = waybillId.ToString();
        p["car_number"] = carNumber;
        p["driver_tin"] = driverTin;
        p["chek_driver_tin"] = checkDriverTin.ToString();
        p["driver_name"] = driverName;
        p["trans_id"] = transId.ToString();
        p["trans_txt"] = transTxt ?? string.Empty;
        p["reception_info"] = receptionInfo ?? string.Empty;
        p["receiver_info"] = receiverInfo ?? string.Empty;

        var result = await _soap.SendAsync("save_waybill_transporter", p, ct);
        return int.TryParse(result.Value, out var val) ? val : -1;
    }

    /// <summary>
    /// Sends (activates) a transporter waybill with a begin date. Returns waybill number via out param.
    /// </summary>
    public async Task<(int Result, string WaybillNumber)> SendWaybillTransporterAsync(int waybillId,
        DateTime beginDate, CancellationToken ct = default)
    {
        var p = _soap.AuthParams();
        p["waybill_id"] = waybillId.ToString();
        p["begin_date"] = beginDate.ToString("yyyy-MM-ddTHH:mm:ss");

        var result = await _soap.SendAsync("send_waybill_transporter", p, ct);
        var code = int.TryParse(
            result.Descendants("send_waybill_transporterResult").FirstOrDefault()?.Value ?? result.Value,
            out var val) ? val : -1;
        var number = XmlSerializer.ParseString(result, "waybill_number") ?? string.Empty;
        return (code, number);
    }

    /// <summary>
    /// Transporter rejects a waybill.
    /// </summary>
    public async Task<bool> RejectWaybillTransporterAsync(int waybillId, CancellationToken ct = default)
    {
        var p = _soap.AuthParams();
        p["waybill_id"] = waybillId.ToString();

        var result = await _soap.SendAsync("reject_waybill", p, ct);
        return bool.TryParse(result.Descendants("reject_waybillResult").FirstOrDefault()?.Value ?? result.Value,
            out var val) && val;
    }

    /// <summary>
    /// Transporter closes a waybill.
    /// </summary>
    public async Task<int> CloseWaybillTransporterAsync(int waybillId, string receptionInfo,
        string receiverInfo, DateTime deliveryDate, CancellationToken ct = default)
    {
        var p = _soap.AuthParams();
        p["waybill_id"] = waybillId.ToString();
        p["reception_info"] = receptionInfo;
        p["receiver_info"] = receiverInfo;
        p["delivery_date"] = deliveryDate.ToString("yyyy-MM-ddTHH:mm:ss");

        var result = await _soap.SendAsync("close_waybill_transporter", p, ct);
        return int.TryParse(result.Value, out var val) ? val : -1;
    }

    #endregion

    #region E. Invoice

    /// <summary>
    /// Creates/assigns invoice for a waybill. Returns (returnCode, invoiceId).
    /// Return codes: 1=success, -1=error, -101=already used/32 days passed, -100=auth error.
    /// </summary>
    public async Task<(int ReturnCode, int InvoiceId)> SaveInvoiceAsync(int waybillId, int inInvId = 0,
        CancellationToken ct = default)
    {
        var p = _soap.AuthParams();
        p["waybill_id"] = waybillId.ToString();
        p["in_inv_id"] = inInvId.ToString();

        var result = await _soap.SendAsync("save_invoice", p, ct);
        var returnCode = int.TryParse(
            result.Descendants("save_invoiceResult").FirstOrDefault()?.Value ?? result.Value,
            out var rc) ? rc : -1;

        var outInvId = XmlSerializer.ParseNullableInt(result, "out_inv_id") ?? 0;
        return (returnCode, outInvId);
    }

    #endregion

    #region F. Waybill Templates

    /// <summary>
    /// Saves a waybill template. Returns: 1=success, -1=error, -100=auth error.
    /// </summary>
    public async Task<int> SaveWaybillTemplateAsync(string templateName, WaybillModel waybill,
        CancellationToken ct = default)
    {
        var p = _soap.AuthParams();
        p["v_name"] = templateName;
        p["waybill"] = XmlSerializer.BuildWaybillXml(waybill);

        var result = await _soap.SendAsync("save_waybill_template", p, ct);
        return int.TryParse(result.Value, out var val) ? val : -1;
    }

    /// <summary>
    /// Gets list of waybill templates. Returns XML node with template list.
    /// </summary>
    public async Task<XElement> GetWaybillTemplatesAsync(CancellationToken ct = default)
    {
        var p = _soap.AuthParams();
        var result = await _soap.SendAsync("get_waybill_templates", p, ct);
        return result;
    }

    /// <summary>
    /// Gets a single waybill template by ID. Returns the waybill model from the template.
    /// </summary>
    public async Task<WaybillModel?> GetWaybillTemplateAsync(int templateId, CancellationToken ct = default)
    {
        var p = _soap.AuthParams();
        p["id"] = templateId.ToString();

        var result = await _soap.SendAsync("get_waybill_template", p, ct);
        var waybillNode = result.Descendants("WAYBILL").FirstOrDefault();
        return waybillNode != null ? XmlSerializer.ParseWaybill(waybillNode) : null;
    }

    /// <summary>
    /// Deletes a waybill template. Returns: 1=success, -1=error, -100=auth error.
    /// </summary>
    public async Task<int> DeleteWaybillTemplateAsync(int templateId, CancellationToken ct = default)
    {
        var p = _soap.AuthParams();
        p["id"] = templateId.ToString();

        var result = await _soap.SendAsync("delete_waybill_template", p, ct);
        return int.TryParse(result.Value, out var val) ? val : -1;
    }

    #endregion

    #region G. Barcode / Product Catalog

    /// <summary>
    /// Saves a barcode entry. Returns: 1=success, -1=error, -100=auth error.
    /// </summary>
    public async Task<int> SaveBarCodeAsync(string barCode, string goodsName, int unitId,
        string unitTxt, int aId, CancellationToken ct = default)
    {
        var p = _soap.AuthParams();
        p["bar_code"] = barCode;
        p["goods_name"] = goodsName;
        p["unit_id"] = unitId.ToString();
        p["unit_txt"] = unitTxt;
        p["a_id"] = aId.ToString();

        var result = await _soap.SendAsync("save_bar_code", p, ct);
        return int.TryParse(result.Value, out var val) ? val : -1;
    }

    /// <summary>
    /// Deletes a barcode entry. Returns: 1=success, -1=error, -100=auth error.
    /// </summary>
    public async Task<int> DeleteBarCodeAsync(string barCode, CancellationToken ct = default)
    {
        var p = _soap.AuthParams();
        p["bar_code"] = barCode;

        var result = await _soap.SendAsync("delete_bar_code", p, ct);
        return int.TryParse(result.Value, out var val) ? val : -1;
    }

    /// <summary>
    /// Gets barcode entries. Pass empty string for all barcodes.
    /// </summary>
    public async Task<List<BarCode>> GetBarCodesAsync(string barCode = "", CancellationToken ct = default)
    {
        var p = _soap.AuthParams();
        p["bar_code"] = barCode;

        var result = await _soap.SendAsync("get_bar_codes", p, ct);
        var list = new List<BarCode>();
        foreach (var el in result.Descendants("bar_code").Where(e => e.HasElements)
            .Concat(result.Descendants("BAR_CODE").Where(e => e.HasElements)))
        {
            list.Add(new BarCode
            {
                BAR_CODE = XmlSerializer.ParseString(el, "bar_code")
                    ?? XmlSerializer.ParseString(el, "BAR_CODE") ?? string.Empty,
                GOODS_NAME = XmlSerializer.ParseString(el, "goods_name")
                    ?? XmlSerializer.ParseString(el, "GOODS_NAME") ?? string.Empty,
                UNIT_ID = XmlSerializer.ParseInt(el, "unit_id") != 0
                    ? XmlSerializer.ParseInt(el, "unit_id")
                    : XmlSerializer.ParseInt(el, "UNIT_ID"),
                UNIT_TXT = XmlSerializer.ParseString(el, "unit_txt")
                    ?? XmlSerializer.ParseString(el, "UNIT_TXT"),
                A_ID = XmlSerializer.ParseInt(el, "a_id") != 0
                    ? XmlSerializer.ParseInt(el, "a_id")
                    : XmlSerializer.ParseInt(el, "A_ID")
            });
        }
        return list;
    }

    #endregion

    #region H. Vehicle Plate Management

    /// <summary>
    /// Saves a car number. Returns: 1=success, -1=error, -100=auth error.
    /// </summary>
    public async Task<int> SaveCarNumberAsync(string carNumber, CancellationToken ct = default)
    {
        var p = _soap.AuthParams();
        p["car_number"] = carNumber;

        var result = await _soap.SendAsync("save_car_numbers", p, ct);
        return int.TryParse(result.Value, out var val) ? val : -1;
    }

    /// <summary>
    /// Deletes a car number. Returns: 1=success, -1=error, -100=auth error.
    /// </summary>
    public async Task<int> DeleteCarNumberAsync(string carNumber, CancellationToken ct = default)
    {
        var p = _soap.AuthParams();
        p["car_number"] = carNumber;

        var result = await _soap.SendAsync("delete_car_numbers", p, ct);
        return int.TryParse(result.Value, out var val) ? val : -1;
    }

    /// <summary>
    /// Gets list of saved car numbers.
    /// </summary>
    public async Task<List<string>> GetCarNumbersAsync(CancellationToken ct = default)
    {
        var p = _soap.AuthParams();

        var result = await _soap.SendAsync("get_car_numbers", p, ct);
        return result.Descendants("car_number")
            .Concat(result.Descendants("CAR_NUMBER"))
            .Select(el => el.Value)
            .Where(v => !string.IsNullOrWhiteSpace(v))
            .ToList();
    }

    #endregion

    #region I. Utility Methods

    /// <summary>
    /// Gets the name of an entity/person by their TIN (Tax Identification Number).
    /// </summary>
    public async Task<string> GetNameFromTinAsync(string tin, CancellationToken ct = default)
    {
        var p = _soap.AuthParams();
        p["tin"] = tin;

        var result = await _soap.SendAsync("get_name_from_tin", p, ct);
        return result.Descendants("get_name_from_tinResult").FirstOrDefault()?.Value ?? result.Value;
    }

    #endregion

    #region Private Helpers

    private static void AddFilterParams(Dictionary<string, object?> p, WaybillSearchFilter filter,
        bool isBuyer, bool isEx)
    {
        p["itypes"] = filter.Types ?? string.Empty;

        if (isBuyer)
            p["seller_tin"] = filter.SellerTin ?? string.Empty;
        else
            p["buyer_tin"] = filter.BuyerTin ?? string.Empty;

        p["statuses"] = filter.Statuses ?? string.Empty;
        p["car_number"] = filter.CarNumber ?? string.Empty;
        p["begin_date_s"] = filter.BeginDateStart?.ToString("yyyy-MM-ddTHH:mm:ss") ?? string.Empty;
        p["begin_date_e"] = filter.BeginDateEnd?.ToString("yyyy-MM-ddTHH:mm:ss") ?? string.Empty;
        p["create_date_s"] = filter.CreateDateStart?.ToString("yyyy-MM-ddTHH:mm:ss") ?? string.Empty;
        p["create_date_e"] = filter.CreateDateEnd?.ToString("yyyy-MM-ddTHH:mm:ss") ?? string.Empty;
        p["driver_tin"] = filter.DriverTin ?? string.Empty;
        p["delivery_date_s"] = filter.DeliveryDateStart?.ToString("yyyy-MM-ddTHH:mm:ss") ?? string.Empty;
        p["delivery_date_e"] = filter.DeliveryDateEnd?.ToString("yyyy-MM-ddTHH:mm:ss") ?? string.Empty;
        p["full_amount"] = filter.FullAmount?.ToString() ?? string.Empty;
        p["waybill_number"] = filter.WaybillNumber ?? string.Empty;
        p["close_date_s"] = filter.CloseDateStart?.ToString("yyyy-MM-ddTHH:mm:ss") ?? string.Empty;
        p["close_date_e"] = filter.CloseDateEnd?.ToString("yyyy-MM-ddTHH:mm:ss") ?? string.Empty;
        p["s_user_ids"] = filter.SUserIds ?? string.Empty;
        p["comment"] = filter.Comment ?? string.Empty;

        if (isEx)
            p["is_confirmed"] = filter.IsConfirmed?.ToString() ?? "-1";
    }

    private static List<WaybillListItem> ParseWaybillList(XElement result)
    {
        var list = new List<WaybillListItem>();
        foreach (var el in result.Descendants("WAYBILL"))
        {
            list.Add(XmlSerializer.ParseWaybillListItem(el));
        }
        return list;
    }

    #endregion
}
