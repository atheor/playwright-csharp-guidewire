# Workflows Layer

**Project:** `PlaywrightGuidewire.Workflows`

The Workflows layer is the orchestration layer. It connects the Pages (web UI) and Services (D365) layers to implement complete, end-to-end business operations. Tests call workflows; workflows never call tests.

---

## Responsibilities

- Orchestrate multi-page UI flows (login → search → wizard → summary)
- Coordinate cross-system operations (submit claim in Guidewire → sync case to D365)
- Translate domain models into page-level actions
- Return strongly-typed result objects back to tests
- Provide interfaces so tests are not coupled to concrete implementations

---

## Folder Structure

```
PlaywrightGuidewire.Workflows/
├── Interfaces/
│   ├── IClaimWorkflow.cs      ← Contract for all claim operations
│   └── IPolicyWorkflow.cs     ← Contract for all policy operations
├── Claims/
│   └── ClaimWorkflow.cs       ← Full claim submission + D365 sync
├── Policy/
│   └── PolicyWorkflow.cs      ← Policy lookup
└── WorkflowFactory.cs         ← Creates workflow instances with IPage injection
```

---

## Interfaces

### IClaimWorkflow

```csharp
public interface IClaimWorkflow
{
    // Submit the New Claim wizard and sync the resulting claim to D365.
    // Returns a ClaimResult with D365CaseId populated on success.
    Task<ClaimResult> CreateNewClaimAsync(
        ClaimModel claim,
        string? coverageCode = null,
        CancellationToken ct = default);

    // Look up a single claim by its Guidewire claim number.
    // Returns null if not found.
    Task<ClaimResult?> FindClaimByNumberAsync(
        string claimNumber,
        CancellationToken ct = default);

    // Find all claims for a policy. Returns an empty list if none found.
    Task<IReadOnlyList<ClaimResult>> FindClaimsByPolicyNumberAsync(
        string policyNumber,
        CancellationToken ct = default);
}
```

### IPolicyWorkflow

```csharp
public interface IPolicyWorkflow
{
    // Look up a policy by number. Returns null if not found.
    Task<PolicyResult?> FindPolicyByNumberAsync(
        string policyNumber,
        CancellationToken ct = default);
}
```

---

## ClaimWorkflow

The most complex workflow in the framework. Implements the full claim creation scenario:

### CreateNewClaimAsync — Step by Step

```
1. Navigate to BaseUrl
2. LoginPage.LoginAsync(credentials)          → PolicySearchPage
3. PolicySearchPage.StartNewClaimForPolicyAsync(policyNumber)
                                              → ClaimBasicInfoStep
4. ClaimBasicInfoStep.FillAndNextAsync(claim) → ClaimLossDetailsStep
5. ClaimLossDetailsStep.FillAndNextAsync(claim)→ ClaimCoveragesStep
6. ClaimCoveragesStep.SelectCoverageAndNextAsync(coverageCode)
                                              → ClaimReviewStep
7. ClaimReviewStep.SubmitAsync()              → ClaimSummaryPage
8. ClaimSummaryPage.ReadSummaryAsync()        → ClaimResult (no D365CaseId yet)
9. SyncClaimToD365Async(result)               → D365CaseId
10. Return ClaimResult with D365CaseId
```

The D365 sync step (`SyncClaimToD365Async`) is isolated as a private method. It builds a `D365CaseModel` from the `ClaimResult` and calls `ID365Service.CreateCaseAsync()`. If D365 is unavailable, the exception is caught, logged, and `D365CaseId` remains null — the test does not fail because of a D365 connectivity issue unless the test explicitly asserts on `D365CaseId`.

### FindClaimByNumberAsync

```
1. Navigate → login
2. NavigationBar.GoToClaimsMenuAsync()
3. ClaimSearchPage.SearchByClaimNumberAsync(claimNumber)
4. If no results → return null
5. ClaimSearchPage.SelectClaimAsync(claimNumber) → ClaimSummaryPage
6. ClaimSummaryPage.ReadSummaryAsync()            → ClaimResult
```

---

## PolicyWorkflow

A simpler workflow demonstrating the standard login → search → summary pattern:

```
1. Navigate → login → PolicySearchPage
2. PolicySearchPage.SearchForPolicyAsync(policyNumber)
3. If no results → return null
4. SelectFirstSearchResultAsync() → PolicySummaryPage
5. PolicySummaryPage.ReadSummaryAsync() → PolicyResult
```

---

## WorkflowFactory

`WorkflowFactory` is a singleton registered in the DI container. Its job is to bridge the DI-managed services (`ID365Service`, `TestSettings`, `ILoggerFactory`) with the per-test Playwright `IPage`, which cannot be registered in DI because Playwright creates a new page instance for each test.

```csharp
public class WorkflowFactory
{
    public WorkflowFactory(ID365Service d365, TestSettings settings, ILoggerFactory loggerFactory) { ... }

    // Call once per test, passing the Playwright IPage for that test
    public IClaimWorkflow Claims(IPage page) => new ClaimWorkflow(page, _d365, _settings, _loggerFactory);
    public IPolicyWorkflow Policy(IPage page) => new PolicyWorkflow(page, _settings, _loggerFactory);
}
```

Usage in a test:

```csharp
// Page is provided by Playwright NUnit base class
var claimWorkflow = _workflowFactory.Claims(Page);
var result = await claimWorkflow.CreateNewClaimAsync(claim);
```

This design means:
- Workflows are cheap to create — they are just a bundle of pre-wired references
- The DI container owns the expensive singletons (HTTP client pool, config)
- `IPage` lifetime is correctly scoped to the test, not the container

See [Dependency Injection](../patterns/dependency-injection.md) for the full DI wiring.

---

## Adding a New Workflow

See [Adding a Workflow](../extending/adding-a-workflow.md) for a step-by-step guide.
