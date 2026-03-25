using System.Net.Http.Headers;
using System.Text;
using System.Xml.Linq;
using Microsoft.Extensions.Options;
using WayBill.Integration.Models;

namespace WayBill.Integration;

internal sealed class SoapClient
{
    private static readonly XNamespace SoapNs = "http://schemas.xmlsoap.org/soap/envelope/";
    private static readonly XNamespace TempNs = "http://tempuri.org/";
    private static readonly XNamespace XsiNs = "http://www.w3.org/2001/XMLSchema-instance";
    private static readonly XNamespace XsdNs = "http://www.w3.org/2001/XMLSchema";

    private readonly HttpClient _httpClient;
    private readonly WayBillServiceOptions _options;

    public SoapClient(HttpClient httpClient, IOptions<WayBillServiceOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<XElement> SendAsync(string methodName, Dictionary<string, object?> parameters,
        CancellationToken cancellationToken = default)
    {
        var body = BuildEnvelope(methodName, parameters);
        var content = new StringContent(body, Encoding.UTF8);
        content.Headers.ContentType = new MediaTypeHeaderValue("text/xml") { CharSet = "utf-8" };

        using var request = new HttpRequestMessage(HttpMethod.Post, _options.BaseUrl);
        request.Content = content;
        request.Headers.Add("SOAPAction", $"\"http://tempuri.org/{methodName}\"");

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!string.IsNullOrEmpty(_options.LogFilePath))
        {
            var log = new StringBuilder();
            log.AppendLine($"===== [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {methodName} — REQUEST =====");
            log.AppendLine(XDocument.Parse(body).ToString());
            log.AppendLine();
            log.AppendLine($"===== [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {methodName} — RESPONSE =====");
            log.AppendLine(XDocument.Parse(responseBody).ToString());
            log.AppendLine();
            await File.AppendAllTextAsync(_options.LogFilePath, log.ToString(), cancellationToken);
        }

        var doc = XDocument.Parse(responseBody);

        var soapBody = doc.Descendants(SoapNs + "Body").FirstOrDefault()
            ?? throw new WayBillServiceException("Invalid SOAP response: missing Body element.");

        var fault = soapBody.Element(SoapNs + "Fault");
        if (fault != null)
        {
            var faultString = fault.Element("faultstring")?.Value ?? "Unknown SOAP fault";
            throw new WayBillServiceException($"SOAP Fault: {faultString}");
        }

        var resultElement = soapBody.Elements().FirstOrDefault()
            ?? throw new WayBillServiceException("Empty SOAP response body.");

        // Strip all XML namespaces from the result so callers can use simple
        // element names (e.g. Element("un_id"), Descendants("WAYBILL")) without
        // namespace qualifying every lookup.
        return StripNamespaces(resultElement);
    }

    /// <summary>Recursively removes all namespace declarations and namespace prefixes from an element tree.</summary>
    private static XElement StripNamespaces(XElement element)
    {
        return new XElement(
            element.Name.LocalName,
            element.Attributes()
                   .Where(a => !a.IsNamespaceDeclaration)
                   .Select(a => new XAttribute(a.Name.LocalName, a.Value)),
            element.Nodes().Select(n => n is XElement child ? StripNamespaces(child) : n)
        );
    }

    private static string BuildEnvelope(string methodName, Dictionary<string, object?> parameters)
    {
        var methodElement = new XElement(TempNs + methodName);

        foreach (var param in parameters)
        {
            if (param.Value is XElement xmlParam)
            {
                methodElement.Add(new XElement(TempNs + param.Key, xmlParam));
            }
            else
            {
                methodElement.Add(new XElement(TempNs + param.Key, param.Value?.ToString() ?? string.Empty));
            }
        }

        var envelope = new XElement(SoapNs + "Envelope",
            new XAttribute(XNamespace.Xmlns + "xsi", XsiNs),
            new XAttribute(XNamespace.Xmlns + "xsd", XsdNs),
            new XAttribute(XNamespace.Xmlns + "soap", SoapNs),
            new XElement(SoapNs + "Body", methodElement)
        );

        return "<?xml version=\"1.0\" encoding=\"utf-8\"?>" + envelope.ToString(SaveOptions.DisableFormatting);
    }

    public Dictionary<string, object?> AuthParams()
    {
        return new Dictionary<string, object?>
        {
            ["su"] = _options.ServiceUser,
            ["sp"] = _options.ServicePassword
        };
    }

    public Dictionary<string, object?> AdminParams()
    {
        return new Dictionary<string, object?>
        {
            ["user_name"] = _options.AdminUserName ?? string.Empty,
            ["user_password"] = _options.AdminPassword ?? string.Empty
        };
    }
}
