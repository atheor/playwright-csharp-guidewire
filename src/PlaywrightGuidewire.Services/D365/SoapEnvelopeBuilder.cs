using System.Xml.Linq;

namespace PlaywrightGuidewire.Services.D365;

/// <summary>
/// Builds SOAP 1.1 envelopes for D365 Organization Service calls.
/// Keeps XML construction isolated from service logic.
/// </summary>
internal static class SoapEnvelopeBuilder
{
    private static readonly XNamespace SoapNs = "http://schemas.xmlsoap.org/soap/envelope/";
    private static readonly XNamespace XsiNs = "http://www.w3.org/2001/XMLSchema-instance";
    private static readonly XNamespace XsdNs = "http://www.w3.org/2001/XMLSchema";
    private static readonly XNamespace CrmNs = "http://schemas.microsoft.com/xrm/2011/Contracts";
    private static readonly XNamespace SvcNs = "http://schemas.microsoft.com/xrm/2011/Contracts/Services";

    public static string BuildCreateRequest(string entityName, Dictionary<string, object> attributes)
    {
        var attributeElements = attributes.Select(kvp =>
            new XElement(CrmNs + "KeyValuePairOfstringanyType",
                new XElement(CrmNs + "key", kvp.Key),
                new XElement(CrmNs + "value",
                    new XAttribute(XsiNs + "type", ResolveXsdType(kvp.Value)),
                    kvp.Value.ToString())));

        var envelope = new XDocument(
            new XElement(SoapNs + "Envelope",
                new XAttribute(XNamespace.Xmlns + "soap", SoapNs),
                new XAttribute(XNamespace.Xmlns + "xsi", XsiNs),
                new XAttribute(XNamespace.Xmlns + "xsd", XsdNs),
                new XElement(SoapNs + "Body",
                    new XElement(SvcNs + "Execute",
                        new XElement(SvcNs + "request",
                            new XAttribute(XsiNs + "type", "a:CreateRequest"),
                            new XElement(CrmNs + "Target",
                                new XElement(CrmNs + "Attributes", attributeElements),
                                new XElement(CrmNs + "LogicalName", entityName)))))));

        return envelope.ToString(SaveOptions.DisableFormatting);
    }

    public static string BuildRetrieveMultipleRequest(string entityName, string fetchXml)
    {
        var envelope = new XDocument(
            new XElement(SoapNs + "Envelope",
                new XAttribute(XNamespace.Xmlns + "soap", SoapNs),
                new XElement(SoapNs + "Body",
                    new XElement(SvcNs + "Execute",
                        new XElement(SvcNs + "request",
                            new XAttribute(XsiNs + "type", "b:RetrieveMultipleRequest"),
                            new XElement(CrmNs + "Query",
                                new XAttribute(XsiNs + "type", "b:FetchExpression"),
                                new XElement(CrmNs + "Query", fetchXml)))))));

        return envelope.ToString(SaveOptions.DisableFormatting);
    }

    public static string BuildUpdateStatusRequest(string entityName, string entityId, int stateCode, int statusCode)
    {
        var envelope = new XDocument(
            new XElement(SoapNs + "Envelope",
                new XAttribute(XNamespace.Xmlns + "soap", SoapNs),
                new XElement(SoapNs + "Body",
                    new XElement(SvcNs + "Execute",
                        new XElement(SvcNs + "request",
                            new XAttribute(XsiNs + "type", "b:SetStateRequest"),
                            new XElement(CrmNs + "EntityMoniker",
                                new XElement(CrmNs + "Id", entityId),
                                new XElement(CrmNs + "LogicalName", entityName)),
                            new XElement(CrmNs + "State",
                                new XAttribute(XsiNs + "type", "a:OptionSetValue"),
                                new XElement(CrmNs + "Value", stateCode)),
                            new XElement(CrmNs + "Status",
                                new XAttribute(XsiNs + "type", "a:OptionSetValue"),
                                new XElement(CrmNs + "Value", statusCode)))))));

        return envelope.ToString(SaveOptions.DisableFormatting);
    }

    private static string ResolveXsdType(object value) => value switch
    {
        int => "xsd:int",
        bool => "xsd:boolean",
        DateTime => "xsd:dateTime",
        _ => "xsd:string"
    };
}
