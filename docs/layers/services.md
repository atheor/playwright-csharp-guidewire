# Services Layer

**Project:** `PlaywrightGuidewire.Services`

The Services layer handles all **non-UI integration** with external systems. Currently this means the D365 SOAP integration. It references only `PlaywrightGuidewire.Infrastructure`.

---

## Responsibilities

- Provide a typed, tested contract (`ID365Service`) for all D365 operations
- Implement D365 SOAP communication in `D365SoapService`
- Isolate all XML envelope construction in `SoapEnvelopeBuilder`
- Manage HTTP client lifecycle and Basic auth header configuration
- Wrap all SOAP calls with retry logic from `RetryHelper`

---

## Folder Structure

```
PlaywrightGuidewire.Services/
├── Interfaces/
│   └── ID365Service.cs         ← Contract: all D365 operations
├── D365/
│   ├── D365SoapService.cs      ← HTTP + retry + response parsing
│   └── SoapEnvelopeBuilder.cs  ← XML construction only
└── ServiceRegistration.cs      ← DI extension method
```

---

## ID365Service Interface

All consumers (workflows, and optionally tests) depend only on this interface, never on the concrete implementation. This makes it easy to substitute a test double without changing any consumer code.

```csharp
public interface ID365Service
{
    // Create a new D365 case linked to a Guidewire claim number.
    // Returns the new D365 Case ID (GUID).
    Task<string> CreateCaseAsync(D365CaseModel caseModel, CancellationToken ct = default);

    // Look up a D365 case by Guidewire claim number. Returns null if not found.
    Task<D365CaseModel?> GetCaseByClaimNumberAsync(string claimNumber, CancellationToken ct = default);

    // Update an existing case's status (Active → Resolved, etc.)
    Task UpdateCaseStatusAsync(string caseId, D365CaseStatus status, CancellationToken ct = default);

    // Create or update a D365 account linked to a Guidewire policy.
    // Returns the account ID.
    Task<string> UpsertAccountAsync(D365AccountModel accountModel, CancellationToken ct = default);

    // Connectivity check — throws if the endpoint is unreachable.
    Task PingAsync(CancellationToken ct = default);
}
```

---

## D365SoapService

Implements `ID365Service` using `HttpClient` to call the D365 Organization Service (SOAP 1.1).

### Authentication
Uses HTTP Basic Authentication (`Authorization: Basic base64(user:pass)`). Credentials are pulled from `D365Settings` at construction time and applied to all requests via `DefaultRequestHeaders`.

### Operation: CreateCase
1. Builds a `Dictionary<string, object>` of D365 entity attributes
2. Delegates to `SoapEnvelopeBuilder.BuildCreateRequest("incident", attributes)`
3. POSTs to the endpoint with `SOAPAction: .../Execute`
4. Extracts the new entity GUID from the response XML

### Operation: GetCaseByClaimNumber
1. Builds a FetchXML query filtering on `new_guidewireclaimpolicynumber`
2. Delegates to `SoapEnvelopeBuilder.BuildRetrieveMultipleRequest(..., fetchXml)`
3. Parses the first matching entity from the response

### Operation: UpdateCaseStatus
1. Maps `D365CaseStatus` enum → `(stateCode, statusCode)` pair
2. Delegates to `SoapEnvelopeBuilder.BuildUpdateStatusRequest(...)`
3. POSTs a `SetStateRequest` SOAP message

### Retry
Every SOAP call is wrapped in `RetryHelper.ExecuteWithRetryAsync` with 3 attempts and 1 s initial delay (doubles on each failure). Transient network errors or 503 responses are automatically retried.

---

## SoapEnvelopeBuilder

An `internal static` class that constructs SOAP 1.1 XML envelopes using `System.Xml.Linq` (`XDocument`, `XElement`). It has no dependencies other than the standard library.

### Why a Separate Builder?
- **Testability** — envelope structure can be validated without an HTTP call
- **Readability** — SOAP XML is complex; separating it from service logic keeps `D365SoapService` readable
- **Single Responsibility** — `D365SoapService` owns HTTP concerns; `SoapEnvelopeBuilder` owns XML concerns

### Supported Envelope Types

| Method | SOAP Operation | Description |
|---|---|---|
| `BuildCreateRequest(entityName, attributes)` | Execute (Create) | Creates a new CRM entity |
| `BuildRetrieveMultipleRequest(entityName, fetchXml)` | Execute (RetrieveMultiple) | Queries entities via FetchXML |
| `BuildUpdateStatusRequest(entityName, id, stateCode, statusCode)` | Execute (SetState) | Updates entity state/status |

### XSS / Injection Safety
All user-supplied values passed into FetchXML are sanitised via `EscapeXml()` before embedding in the query:

```csharp
private static string EscapeXml(string value) =>
    value.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;")
         .Replace("\"", "&quot;").Replace("'", "&apos;");
```

This prevents malformed XML and XML injection via claim numbers or other identifiers.

---

## ServiceRegistration

The `AddGuidewireServices()` extension method registers all service-layer dependencies into the DI container:

```csharp
services.AddGuidewireServices();
// Registers:
//   IHttpClientFactory (via AddHttpClient)
//   HttpClient named "D365SoapService" with 30s timeout
//   ID365Service → D365SoapService (Singleton)
```

Called once from `AppFixture.BuildContainer()`.

---

## Extending the Services Layer

To add a new SOAP operation, see [Adding a SOAP Operation](../extending/adding-soap-operation.md).

To replace D365 with a stub for isolated workflow testing:

```csharp
// In a test-specific setup:
var fakeD365 = new FakeD365Service();
var workflow = new ClaimWorkflow(page, fakeD365, testSettings, logger);
```

No changes to production code required because everything depends on `ID365Service`.
