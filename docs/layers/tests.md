# Tests Layer

**Project:** `PlaywrightGuidewire.Tests`

The Tests layer is the outermost layer. It references `PlaywrightGuidewire.Infrastructure` (for models and test data) and `PlaywrightGuidewire.Workflows` (for workflow interfaces). It has no direct dependency on Pages or Services.

---

## Responsibilities

- Define test cases that express business acceptance criteria
- Wire up the DI container once per test session (`AppFixture`)
- Provide a common base class that resolves per-test dependencies (`BaseTest`)
- Use Builders/Mothers for test data — never inline hard-coded strings
- Assert only on domain-level results, not on UI state

---

## Folder Structure

```
PlaywrightGuidewire.Tests/
├── GlobalUsings.cs               ← Global using directives (NUnit, Playwright)
├── Fixtures/
│   └── AppFixture.cs             ← [SetUpFixture] — one-time DI container build
├── Base/
│   └── BaseTest.cs               ← Abstract base for all test classes
├── Claims/
│   ├── NewClaimTests.cs          ← Submit new claim scenarios
│   └── ClaimSearchTests.cs       ← Claim search scenarios
├── Policy/
│   └── PolicyTests.cs            ← Policy lookup scenarios
├── appsettings.json              ← Baseline configuration
└── appsettings.Development.json  ← Local dev overrides
```

---

## AppFixture

`AppFixture` is decorated with `[SetUpFixture]`, making it run once before all tests in the assembly.

### OneTimeSetUp — BuildContainer()

Builds the DI container in a single `ServiceCollection`:

```csharp
var services = new ServiceCollection();
services.AddTestConfiguration();       // TestConfig, TestSettings, D365Settings, BrowserSettings
services.AddGuidewireServices();       // ID365Service → D365SoapService + HttpClient
services.AddSingleton<WorkflowFactory>();
services.AddLogging(b => b.AddConsole().SetMinimumLevel(LogLevel.Information));
AppFixture.Services = services.BuildServiceProvider();
```

The resulting `IServiceProvider` is stored in the static `AppFixture.Services` property, accessible from `BaseTest`.

### OneTimeTearDown — DisposeContainer()

Disposes the `IServiceProvider` (which disposes all `IDisposable` singletons, including the HTTP client factory).

---

## BaseTest

Abstract base class for all test classes. Extends `PageTest` (from `Microsoft.Playwright.NUnit`), which provides the `Page` property — a fresh Playwright `IPage` instance per test.

### SetUp — InitializeWorkflows()

Runs before each test:

```csharp
_workflowFactory = AppFixture.Services.GetRequiredService<WorkflowFactory>();
_browserSettings = AppFixture.Services.GetRequiredService<BrowserSettings>();
```

### ContextOptions Override

Configures Playwright browser context options from settings:

```csharp
public override BrowserNewContextOptions ContextOptions() => new()
{
    ViewportSize = new() { Width = _browserSettings.Viewport.Width, Height = _browserSettings.Viewport.Height },
    IgnoreHTTPSErrors = true
};
```

`IgnoreHTTPSErrors = true` is appropriate for test environments that use self-signed certificates.

---

## Writing Tests

### Test Class Structure

```csharp
[TestFixture]
[Category("Claims"), Category("E2E")]
public class NewClaimTests : BaseTest
{
    [Test]
    public async Task Submit_Auto_Collision_Claim_Creates_Claim_And_D365_Case()
    {
        // Arrange
        var claim = ClaimMother.MinimalAutoLoss();

        // Act
        var workflow = _workflowFactory.Claims(Page);
        var result = await workflow.CreateNewClaimAsync(claim);

        // Assert
        Assert.That(result.ClaimNumber, Is.Not.Empty);
        Assert.That(result.Status, Is.EqualTo(ClaimStatus.Open));
        Assert.That(result.D365CaseId, Is.Not.Null);
    }
}
```

### Arrange / Act / Assert Pattern

Every test follows AAA strictly:
- **Arrange** — use Builders or Mothers to prepare test data
- **Act** — call exactly one workflow method
- **Assert** — verify the returned domain result

Tests never interact with `IPage` directly. All UI orchestration is in workflows.

### Test Naming Convention

Tests use the `Subject_Condition_ExpectedResult` format:

```
Submit_Auto_Collision_Claim_Creates_Claim_And_D365_Case
Search_By_Invalid_Claim_Number_Returns_Null
Search_Active_PersonalAuto_Policy_Returns_Summary
```

This makes test failure output immediately readable in CI logs without opening the test body.

---

## Test Categories

| Category | Applied To | Run With |
|---|---|---|
| `Claims` | All claim tests | `--filter "Category=Claims"` |
| `Policy` | All policy tests | `--filter "Category=Policy"` |
| `E2E` | Full end-to-end (UI + API) | `--filter "Category=E2E"` |

Applying both `Claims` and `E2E` allows running only claim E2E tests: `--filter "Category=Claims&Category=E2E"`.

---

## Existing Test Files

### NewClaimTests.cs

| Test | Scenario | Uses |
|---|---|---|
| `Submit_Auto_Collision_Claim_Creates_Claim_And_D365_Case` | Full auto claim submission | `ClaimMother.MinimalAutoLoss()` |
| `Submit_Auto_Theft_Claim_Reflects_Theft_Loss_Type` | Verify theft loss type is persisted | `ClaimMother.AutoTheft()` |
| `Submit_Property_Fire_Claim_Creates_Claim` | Property fire coverage | `ClaimMother.PropertyFireLoss()` |
| `Submit_Custom_Claim_Via_Builder_Creates_Claim` | Custom claim via builder | `new ClaimBuilder()...` |
| `Submit_WorkersComp_Claim_Creates_Claim_And_D365_Case` | Workers comp + D365 sync | `ClaimMother.WorkersCompLoss()` |

### ClaimSearchTests.cs

| Test | Scenario |
|---|---|
| `Search_By_Valid_Claim_Number_Returns_Claim` | Happy path: found |
| `Search_By_Invalid_Claim_Number_Returns_Null` | Negative: not found |
| `Search_By_Policy_Number_Returns_All_Policy_Claims` | Multi-result search |

### PolicyTests.cs

| Test | Scenario |
|---|---|
| `Search_Active_PersonalAuto_Policy_Returns_Summary` | Happy path: found |
| `Search_NonExistent_Policy_Returns_Null` | Negative: not found |
| `Search_Active_HomeOwners_Policy_Returns_InForce_Status` | Status assertion |

---

## Adding a Test

See [Adding a Test](../extending/adding-a-test.md) for a step-by-step guide.
