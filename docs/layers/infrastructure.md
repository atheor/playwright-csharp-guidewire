# Infrastructure Layer

**Project:** `PlaywrightGuidewire.Infrastructure`

The Infrastructure layer is the foundation of the framework. It has **no external project references** — it does not depend on Playwright, NUnit, or any HTTP library. Every other project in the solution references it.

---

## Responsibilities

- Define the **domain models** that flow through all layers
- Provide **configuration** classes mapped from `appsettings.json`
- Provide **test data builders** and **object mothers**
- Provide **cross-cutting helpers** (retry logic)

---

## Folder Structure

```
PlaywrightGuidewire.Infrastructure/
├── Config/
│   ├── TestConfig.cs             ← Root configuration POCO
│   └── ConfigurationLoader.cs    ← IConfiguration builder + DI extension
├── Models/
│   ├── Claims/
│   │   ├── ClaimModel.cs         ← Input model for creating a claim
│   │   └── ClaimResult.cs        ← Output model returned by workflows/pages
│   ├── Policy/
│   │   ├── PolicyModel.cs        ← Input model for policy data
│   │   └── PolicyResult.cs       ← Output model for policy lookups
│   └── D365/
│       └── D365Models.cs         ← D365CaseModel, D365AccountModel, enums
├── TestData/
│   ├── Builders/
│   │   ├── ClaimBuilder.cs       ← Fluent builder for ClaimModel
│   │   └── PolicyBuilder.cs      ← Fluent builder for PolicyModel
│   └── Mothers/
│       ├── ClaimMother.cs        ← Named claim presets
│       └── PolicyMother.cs       ← Named policy presets
└── Helpers/
    └── RetryHelper.cs            ← Async retry with exponential back-off
```

---

## Domain Models

### ClaimModel
The input model used to drive the New Claim wizard. It carries all data needed to fill every step of the form.

| Property | Type | Description |
|---|---|---|
| `PolicyNumber` | string | Policy to file against |
| `CoverageType` | enum | Auto, Property, Liability, WorkersComp, Commercial |
| `LossType` | enum | Collision, Theft, Fire, etc. |
| `LossDate` | DateTime | Date the loss occurred |
| `LossDescription` | string | Narrative description of the loss |
| `LossLocation` | string | Address of the loss |
| `Claimant` | ClaimantInfo | First/last name, phone, email |
| `Vehicle` | VehicleInfo? | Make, model, year, VIN, plate (auto claims) |
| `Property` | PropertyInfo? | Address details (property claims) |

### ClaimResult
The output returned from workflows after a claim is submitted.

| Property | Type | Description |
|---|---|---|
| `ClaimNumber` | string | Guidewire-assigned claim number |
| `PolicyNumber` | string | Source policy number |
| `Status` | ClaimStatus | Open, InReview, Approved, etc. |
| `AssignedTo` | string | Adjuster assigned to the claim |
| `CreatedDate` | DateTime | Creation timestamp |
| `D365CaseId` | string? | Linked D365 case ID (populated after sync) |

### PolicyModel / PolicyResult
Equivalent structures for policies. `PolicyModel` carries input data; `PolicyResult` is returned from lookups.

### D365CaseModel / D365AccountModel
Models used exclusively by the Services layer to communicate with D365. The `GuidewireClaimNumber` / `GuidewirePolicyNumber` fields are the integration keys linking D365 records back to Guidewire.

---

## Configuration

### TestConfig
Root POCO with three sub-sections:

```csharp
public class TestConfig
{
    public TestSettings TestSettings { get; set; }
    public D365Settings D365Settings { get; set; }
    public BrowserSettings BrowserSettings { get; set; }
}
```

### ConfigurationLoader
Builds the `IConfiguration` stack and binds it to `TestConfig`. Also provides an `AddTestConfiguration()` extension method for `IServiceCollection`:

```csharp
services.AddTestConfiguration(); // registers TestConfig, TestSettings, D365Settings, BrowserSettings
```

See [Configuration](../configuration.md) for the full schema and environment variable reference.

---

## Test Data: Builders

Builders use the **Fluent Builder pattern**. Every `With*()` method returns `this`, enabling method chaining. `Build()` creates an immutable copy of the accumulated state.

```csharp
var claim = new ClaimBuilder()
    .WithPolicyNumber("PA-100001")
    .WithCoverageType(CoverageType.Auto)
    .WithLossType(LossType.Collision)
    .WithVehicle("Toyota", "Camry", 2021)
    .Build();
```

All `With*()` methods are optional — sensible defaults are set in the builder's field declarations. Only override what is relevant to the test scenario.

See [Builder Pattern](../patterns/builder-pattern.md) for design details.

---

## Test Data: Object Mothers

Mothers are static classes providing pre-named, fully-configured `ClaimModel` / `PolicyModel` instances that represent common business scenarios.

```csharp
var claim = ClaimMother.MinimalAutoLoss();      // rear-end collision
var claim = ClaimMother.AutoTheft();            // vehicle theft
var claim = ClaimMother.PropertyFireLoss();     // kitchen fire
var claim = ClaimMother.PropertyWindHailLoss(); // storm damage
var claim = ClaimMother.WorkersCompLoss();      // employee injury
```

Mothers are implemented using builders internally — they are canonical `ClaimBuilder` presets expressed as named methods.

See [Object Mother](../patterns/object-mother.md) for design details.

---

## Helpers

### RetryHelper
Provides async retry execution with exponential back-off. Used primarily in the Services layer for transient D365 SOAP failures.

```csharp
// Returns T after up to 3 attempts, doubling delay each time
var result = await RetryHelper.ExecuteWithRetryAsync(
    () => SomeFlakyOperationAsync(),
    maxAttempts: 3,
    delayMs: 1000,
    logger: _logger);
```

The helper doubles `delayMs` on each failure: 1 s → 2 s → 4 s by default.
