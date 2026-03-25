using System.Xml.Linq;
using WayBill.Integration.Models;

namespace WayBill.Integration;

internal static class XmlSerializer
{
    private static readonly XNamespace Ns = "http://tempuri.org/";

    public static XElement BuildWaybillXml(WaybillModel waybill)
    {
        var el = new XElement("WAYBILL");

        el.Add(new XElement("SUB_WAYBILLS",
            waybill.SUB_WAYBILLS.Select(s => new XElement("SUB_WAYBILL",
                new XElement("ID", s.ID),
                new XElement("WAYBILL_NUMBER", s.WAYBILL_NUMBER ?? string.Empty)
            ))
        ));

        el.Add(new XElement("GOODS_LIST",
            waybill.GOODS_LIST.Select(g =>
            {
                var goods = new XElement("GOODS",
                    new XElement("ID", g.ID),
                    new XElement("W_NAME", g.W_NAME),
                    new XElement("UNIT_ID", g.UNIT_ID),
                    new XElement("UNIT_TXT", g.UNIT_TXT ?? string.Empty),
                    new XElement("QUANTITY", g.QUANTITY),
                    new XElement("PRICE", g.PRICE),
                    new XElement("STATUS", g.STATUS),
                    new XElement("AMOUNT", g.AMOUNT),
                    new XElement("BAR_CODE", g.BAR_CODE ?? string.Empty),
                    new XElement("A_ID", g.A_ID),
                    new XElement("VAT_TYPE", g.VAT_TYPE)
                );
                if (g.QUANTITY_EXT.HasValue)
                    goods.Add(new XElement("QUANTITY_EXT", g.QUANTITY_EXT.Value));
                if (!string.IsNullOrEmpty(g.WOOD_LABEL))
                    goods.Add(new XElement("WOOD_LABEL", g.WOOD_LABEL));
                if (g.W_ID.HasValue)
                    goods.Add(new XElement("W_ID", g.W_ID.Value));
                return goods;
            })
        ));

        if (waybill.WOOD_DOCS_LIST.Count > 0)
        {
            el.Add(new XElement("WOOD_DOCS_LIST",
                waybill.WOOD_DOCS_LIST.Select(w => new XElement("WOODDOCUMENT",
                    new XElement("ID", w.ID),
                    new XElement("DOC_N", w.DOC_N ?? string.Empty),
                    new XElement("DOC_DATE", w.DOC_DATE?.ToString("yyyy-MM-ddTHH:mm:ss") ?? string.Empty),
                    new XElement("DOC_DESC", w.DOC_DESC ?? string.Empty),
                    new XElement("STATUS", w.STATUS)
                ))
            ));
        }

        el.Add(new XElement("ID", waybill.ID));
        el.Add(new XElement("TYPE", waybill.TYPE));
        el.Add(new XElement("BUYER_TIN", waybill.BUYER_TIN ?? string.Empty));
        el.Add(new XElement("CHEK_BUYER_TIN", waybill.CHEK_BUYER_TIN));
        el.Add(new XElement("BUYER_NAME", waybill.BUYER_NAME ?? string.Empty));
        el.Add(new XElement("START_ADDRESS", waybill.START_ADDRESS ?? string.Empty));
        el.Add(new XElement("END_ADDRESS", waybill.END_ADDRESS ?? string.Empty));
        el.Add(new XElement("DRIVER_TIN", waybill.DRIVER_TIN ?? string.Empty));
        el.Add(new XElement("CHEK_DRIVER_TIN", waybill.CHEK_DRIVER_TIN));
        el.Add(new XElement("DRIVER_NAME", waybill.DRIVER_NAME ?? string.Empty));
        el.Add(new XElement("TRANSPORT_COAST", waybill.TRANSPORT_COAST));
        el.Add(new XElement("TRANSPORTER_TIN", waybill.TRANSPORTER_TIN ?? string.Empty));
        el.Add(new XElement("RECEPTION_INFO", waybill.RECEPTION_INFO ?? string.Empty));
        el.Add(new XElement("RECEIVER_INFO", waybill.RECEIVER_INFO ?? string.Empty));
        el.Add(new XElement("DELIVERY_DATE", waybill.DELIVERY_DATE?.ToString("yyyy-MM-ddTHH:mm:ss") ?? string.Empty));
        el.Add(new XElement("STATUS", waybill.STATUS));
        el.Add(new XElement("SELER_UN_ID", waybill.SELER_UN_ID));
        el.Add(new XElement("PAR_ID", waybill.PAR_ID?.ToString() ?? string.Empty));
        el.Add(new XElement("FULL_AMOUNT", waybill.FULL_AMOUNT?.ToString() ?? string.Empty));
        el.Add(new XElement("CAR_NUMBER", waybill.CAR_NUMBER ?? string.Empty));
        el.Add(new XElement("WAYBILL_NUMBER", waybill.WAYBILL_NUMBER ?? string.Empty));
        el.Add(new XElement("S_USER_ID", waybill.S_USER_ID?.ToString() ?? string.Empty));
        el.Add(new XElement("BEGIN_DATE", waybill.BEGIN_DATE?.ToString("yyyy-MM-ddTHH:mm:ss") ?? string.Empty));
        el.Add(new XElement("TRAN_COST_PAYER", waybill.TRAN_COST_PAYER?.ToString() ?? string.Empty));
        el.Add(new XElement("TRANS_ID", waybill.TRANS_ID?.ToString() ?? string.Empty));
        el.Add(new XElement("TRANS_TXT", waybill.TRANS_TXT ?? string.Empty));
        el.Add(new XElement("COMMENT", waybill.COMMENT ?? string.Empty));

        if (waybill.CATEGORY.HasValue)
            el.Add(new XElement("CATEGORY", waybill.CATEGORY.Value));
        if (waybill.IS_MED.HasValue)
            el.Add(new XElement("IS_MED", waybill.IS_MED.Value));

        return el;
    }

    public static WaybillModel ParseWaybill(XElement el)
    {
        var model = new WaybillModel
        {
            ID = ParseInt(el, "ID"),
            TYPE = ParseInt(el, "TYPE"),
            BUYER_TIN = ParseString(el, "BUYER_TIN"),
            CHEK_BUYER_TIN = ParseInt(el, "CHEK_BUYER_TIN"),
            BUYER_NAME = ParseString(el, "BUYER_NAME"),
            START_ADDRESS = ParseString(el, "START_ADDRESS"),
            END_ADDRESS = ParseString(el, "END_ADDRESS"),
            DRIVER_TIN = ParseString(el, "DRIVER_TIN"),
            CHEK_DRIVER_TIN = ParseInt(el, "CHEK_DRIVER_TIN"),
            DRIVER_NAME = ParseString(el, "DRIVER_NAME"),
            TRANSPORT_COAST = ParseDecimal(el, "TRANSPORT_COAST"),
            TRANSPORTER_TIN = ParseString(el, "TRANSPORTER_TIN"),
            RECEPTION_INFO = ParseString(el, "RECEPTION_INFO"),
            RECEIVER_INFO = ParseString(el, "RECEIVER_INFO"),
            DELIVERY_DATE = ParseDateTime(el, "DELIVERY_DATE"),
            STATUS = ParseInt(el, "STATUS"),
            SELER_UN_ID = ParseInt(el, "SELER_UN_ID"),
            PAR_ID = ParseNullableInt(el, "PAR_ID"),
            FULL_AMOUNT = ParseNullableDecimal(el, "FULL_AMOUNT"),
            CAR_NUMBER = ParseString(el, "CAR_NUMBER"),
            WAYBILL_NUMBER = ParseString(el, "WAYBILL_NUMBER"),
            S_USER_ID = ParseNullableInt(el, "S_USER_ID"),
            BEGIN_DATE = ParseDateTime(el, "BEGIN_DATE"),
            TRAN_COST_PAYER = ParseNullableInt(el, "TRAN_COST_PAYER"),
            TRANS_ID = ParseNullableInt(el, "TRANS_ID"),
            TRANS_TXT = ParseString(el, "TRANS_TXT"),
            COMMENT = ParseString(el, "COMMENT"),
            CATEGORY = ParseNullableInt(el, "CATEGORY"),
            IS_MED = ParseNullableInt(el, "IS_MED"),
            CREATE_DATE = ParseDateTime(el, "CREATE_DATE"),
            ACTIVATE_DATE = ParseDateTime(el, "ACTIVATE_DATE"),
            CLOSE_DATE = ParseDateTime(el, "CLOSE_DATE"),
            CUST_STATUS = ParseNullableInt(el, "CUST_STATUS"),
            CUST_NAME = ParseString(el, "CUST_NAME")
        };

        var goodsList = GetChild(el, "GOODS_LIST");
        if (goodsList != null)
        {
            foreach (var g in GetChildren(goodsList, "GOODS"))
            {
                model.GOODS_LIST.Add(new GoodsItem
                {
                    ID = ParseInt(g, "ID"),
                    W_NAME = ParseString(g, "W_NAME") ?? string.Empty,
                    UNIT_ID = ParseInt(g, "UNIT_ID"),
                    UNIT_TXT = ParseString(g, "UNIT_TXT"),
                    QUANTITY = ParseDecimal(g, "QUANTITY"),
                    PRICE = ParseDecimal(g, "PRICE"),
                    STATUS = ParseInt(g, "STATUS", 1),
                    AMOUNT = ParseDecimal(g, "AMOUNT"),
                    BAR_CODE = ParseString(g, "BAR_CODE"),
                    A_ID = ParseInt(g, "A_ID"),
                    VAT_TYPE = ParseInt(g, "VAT_TYPE"),
                    QUANTITY_EXT = ParseNullableDecimal(g, "QUANTITY_EXT"),
                    WOOD_LABEL = ParseString(g, "WOOD_LABEL"),
                    W_ID = ParseNullableInt(g, "W_ID"),
                    ERROR = ParseNullableInt(g, "ERROR")
                });
            }
        }

        var subWaybills = GetChild(el, "SUB_WAYBILLS");
        if (subWaybills != null)
        {
            foreach (var s in GetChildren(subWaybills, "SUB_WAYBILL"))
            {
                model.SUB_WAYBILLS.Add(new SubWaybill
                {
                    ID = ParseInt(s, "ID"),
                    WAYBILL_NUMBER = ParseString(s, "WAYBILL_NUMBER")
                });
            }
        }

        var woodDocs = GetChild(el, "WOOD_DOCS_LIST");
        if (woodDocs != null)
        {
            foreach (var w in GetChildren(woodDocs, "WOODDOCUMENT"))
            {
                model.WOOD_DOCS_LIST.Add(new WoodDocument
                {
                    ID = ParseInt(w, "ID"),
                    DOC_N = ParseString(w, "DOC_N"),
                    DOC_DATE = ParseDateTime(w, "DOC_DATE"),
                    DOC_DESC = ParseString(w, "DOC_DESC"),
                    STATUS = ParseInt(w, "STATUS", 1)
                });
            }
        }

        return model;
    }

    public static WaybillListItem ParseWaybillListItem(XElement el)
    {
        return new WaybillListItem
        {
            ID = ParseInt(el, "ID"),
            TYPE = ParseInt(el, "TYPE"),
            CREATE_DATE = ParseDateTime(el, "CREATE_DATE"),
            BUYER_TIN = ParseString(el, "BUYER_TIN"),
            BUYER_NAME = ParseString(el, "BUYER_NAME"),
            START_ADDRESS = ParseString(el, "START_ADDRESS"),
            END_ADDRESS = ParseString(el, "END_ADDRESS"),
            DRIVER_TIN = ParseString(el, "DRIVER_TIN"),
            TRANSPORT_COAST = ParseNullableDecimal(el, "TRANSPORT_COAST"),
            RECEPTION_INFO = ParseString(el, "RECEPTION_INFO"),
            RECEIVER_INFO = ParseString(el, "RECEIVER_INFO"),
            DELIVERY_DATE = ParseDateTime(el, "DELIVERY_DATE"),
            STATUS = ParseInt(el, "STATUS"),
            ACTIVATE_DATE = ParseDateTime(el, "ACTIVATE_DATE"),
            PAR_ID = ParseNullableInt(el, "PAR_ID"),
            FULL_AMOUNT = ParseNullableDecimal(el, "FULL_AMOUNT"),
            CAR_NUMBER = ParseString(el, "CAR_NUMBER"),
            WAYBILL_NUMBER = ParseString(el, "WAYBILL_NUMBER"),
            CLOSE_DATE = ParseDateTime(el, "CLOSE_DATE"),
            S_USER_ID = ParseNullableInt(el, "S_USER_ID"),
            BEGIN_DATE = ParseDateTime(el, "BEGIN_DATE"),
            WAYBILL_COMMENT = ParseString(el, "WAYBILL_COMMENT"),
            BUYER_ST = ParseNullableInt(el, "BUYER_ST"),
            SELLER_NAME = ParseString(el, "SELLER_NAME"),
            SELLER_TIN = ParseString(el, "SELLER_TIN"),
            SELLER_ST = ParseNullableInt(el, "SELLER_ST"),
            IS_CONFIRMED = ParseNullableInt(el, "IS_CONFIRMED")
        };
    }

    public static SaveWaybillResult ParseSaveWaybillResult(XElement el)
    {
        var result = new SaveWaybillResult
        {
            STATUS = ParseInt(el, "STATUS"),
            ID = ParseInt(el, "ID")
        };

        var goodsList = GetChild(el, "GOODS_LIST");
        if (goodsList != null)
        {
            foreach (var g in GetChildren(goodsList, "GOODS"))
            {
                result.GOODS_LIST.Add(new GoodsItemResult
                {
                    ID = ParseInt(g, "ID"),
                    ERROR = ParseNullableInt(g, "ERROR")
                });
            }
        }

        return result;
    }

    #region Parse Helpers

    // Finds a direct child element by local name, ignoring namespace.
    private static XElement? GetChild(XElement parent, string localName)
        => parent.Element(localName)
           ?? parent.Elements().FirstOrDefault(e => e.Name.LocalName == localName);

    // Finds all direct child elements by local name, ignoring namespace.
    private static IEnumerable<XElement> GetChildren(XElement parent, string localName)
    {
        var withNs = parent.Elements().Where(e => e.Name.LocalName == localName);
        return withNs.Any() ? withNs : parent.Elements(localName);
    }

    internal static string? ParseString(XElement parent, string name)
    {
        // Use LocalName comparison so namespace-qualified elements (e.g. those
        // inheriting xmlns="http://tempuri.org/" from the SOAP response wrapper)
        // are found regardless of their namespace.
        var el = GetChild(parent, name);
        return string.IsNullOrWhiteSpace(el?.Value) ? null : el.Value;
    }

    internal static int ParseInt(XElement parent, string name, int defaultValue = 0)
    {
        var val = ParseString(parent, name);
        return int.TryParse(val, out var result) ? result : defaultValue;
    }

    internal static int? ParseNullableInt(XElement parent, string name)
    {
        var val = ParseString(parent, name);
        return int.TryParse(val, out var result) ? result : null;
    }

    internal static decimal ParseDecimal(XElement parent, string name, decimal defaultValue = 0)
    {
        var val = ParseString(parent, name);
        return decimal.TryParse(val, System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out var result) ? result : defaultValue;
    }

    internal static decimal? ParseNullableDecimal(XElement parent, string name)
    {
        var val = ParseString(parent, name);
        return decimal.TryParse(val, System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out var result) ? result : null;
    }

    internal static DateTime? ParseDateTime(XElement parent, string name)
    {
        var val = ParseString(parent, name);
        return DateTime.TryParse(val, System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None, out var result) ? result : null;
    }

    #endregion
}
