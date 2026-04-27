# Adding a SOAP Operation

This guide walks through adding a new D365 SOAP operation to the Services layer.

---

## Overview

Adding a new D365 SOAP operation requires changes to three files:

| File | Change |
|---|---|
| `Interfaces/ID365Service.cs` | Add method signature to the interface |
| `D365/SoapEnvelopeBuilder.cs` | Add a method that constructs the SOAP XML envelope |
| `D365/D365SoapService.cs` | Implement the interface method using the envelope builder + HTTP |

---

## Step 1: Add to ID365Service

Define the new operation as a method on the interface. This is the contract that all consumers depend on.

```csharp
// In Interfaces/ID365Service.cs

public interface ID365Service
{
    // ... existing methods ...

    /// <summary>
    /// Closes a D365 case and records a resolution description.
    /// </summary>
    /// <param name="caseId">The D365 case GUID.</param>
    /// <param name="resolutionDescription">Human-readable resolution text.</param>
    Task CloseCaseAsync(
        string caseId,
        string resolutionDescription,
        CancellationToken ct = default);
}
```

---

## Step 2: Add to SoapEnvelopeBuilder

Add a static method that constructs the SOAP XML envelope for the new operation. Use `System.Xml.Linq` (`XDocument`, `XElement`, `XNamespace`).

```csharp
// In D365/SoapEnvelopeBuilder.cs

internal static class SoapEnvelopeBuilder
{
    // ... existing namespaces and methods ...

    /// <summary>
    /// Builds a CloseIncident SOAP request envelope.
    /// </summary>
    internal static string BuildCloseIncidentRequest(string caseId, string resolutionDescription)
    {
        var envelope = new XElement(SoapNs + "Envelope",
            new XAttribute(XNamespace.Xmlns + "s", SoapNs),
            new XElement(SoapNs + "Body",
                new XElement(XrmNs + "Execute",
                    new XElement(XrmNs + "request",
                        new XAttribute(XsiNs + "type", "b:CloseIncidentRequest"),
                        new XElement(XrmNs + "Parameters",
                            // Resolution Activity
                            new XElement(XrmNs + "KeyValuePairOfstringanyType",
                                new XElement(XrmNs + "key", "IncidentResolution"),
                                new XElement(XrmNs + "value",
                                    new XAttribute(XsiNs + "type", "a:Entity"),
                                    new XElement(BNs + "Attributes",
                                        new XElement(BNs + "KeyValuePairOfstringanyType",
                                            new XElement(BNs + "key", "subject"),
                                            new XElement(BNs + "value", EscapeXml(resolutionDescription))
                                        )
                                    ),
                                    new XElement(BNs + "Id", Guid.Empty),
                                    new XElement(BNs + "LogicalName", "incidentresolution")
                                )
                            ),
                            // Case reference
                            new XElement(XrmNs + "KeyValuePairOfstringanyType",
                                new XElement(XrmNs + "key", "IncidentId"),
                                new XElement(XrmNs + "value",
                                    new XAttribute(XsiNs + "type", "a:EntityReference"),
                                    new XElement(BNs + "Id", EscapeXml(caseId)),
                                    new XElement(BNs + "LogicalName", "incident")
                                )
                            )
                        )
                    )
                )
            )
        );

        return new XDocument(envelope).ToString();
    }

    // Always sanitise user-supplied values before embedding in XML
    private static string EscapeXml(string value) =>
        value.Replace("&", "&amp;")
             .Replace("<", "&lt;")
             .Replace(">", "&gt;")
             .Replace("\"", "&quot;")
             .Replace("'", "&apos;");
}
```

> **Security note:** All string values from external sources (claim numbers, descriptions, IDs) must be passed through `EscapeXml()` before embedding in any XML string. Never use string interpolation directly into XML.

---

## Step 3: Implement in D365SoapService

Add the implementation in `D365SoapService.cs`. Use the envelope builder, post via `PostSoapAsync()`, and wrap in `RetryHelper`:

```csharp
// In D365/D365SoapService.cs

public async Task CloseCaseAsync(
    string caseId, string resolutionDescription, CancellationToken ct = default)
{
    _logger.LogInformation("Closing D365 case {CaseId}", caseId);

    await RetryHelper.ExecuteWithRetryAsync(async () =>
    {
        var envelope = SoapEnvelopeBuilder.BuildCloseIncidentRequest(caseId, resolutionDescription);
        var soapAction = $"{SoapActionBase}CloseIncident";

        var response = await PostSoapAsync(envelope, soapAction, ct);
        EnsureSuccessResponse(response, "CloseIncident");
    }, logger: _logger);
}
```

The `PostSoapAsync` and `EnsureSuccessResponse` private helpers are already defined in `D365SoapService` and handle the shared HTTP posting and error-checking logic.

---

## Step 4: Use in a Workflow

```csharp
// In a workflow that needs to close a case after a claim is resolved

await _d365Service.CloseCaseAsync(
    claimResult.D365CaseId!,
    $"Claim {claimResult.ClaimNumber} resolved and closed.");
```

---

## FetchXML Queries

For retrieval operations that query by a field value, use `BuildRetrieveMultipleRequest` with a FetchXML filter:

```csharp
var fetchXml = $@"
    <fetch mapping='logical' count='1'>
        <entity name='incident'>
            <attribute name='incidentid'/>
            <attribute name='statecode'/>
            <filter>
                <condition attribute='new_yourfield'
                           operator='eq'
                           value='{EscapeXml(queryValue)}'/>
            </filter>
        </entity>
    </fetch>";

var envelope = SoapEnvelopeBuilder.BuildRetrieveMultipleRequest("incident", fetchXml);
```

---

## Checklist

- [ ] Method added to `ID365Service` interface (with XML doc comment)
- [ ] Envelope builder method added to `SoapEnvelopeBuilder` (internal static)
- [ ] All user-supplied values passed through `EscapeXml()` in the envelope builder
- [ ] Implementation in `D365SoapService` wraps call in `RetryHelper`
- [ ] Implementation logs at `Information` level with claim/case ID for traceability
- [ ] No credentials or sensitive values are logged
