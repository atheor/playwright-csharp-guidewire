# Architecture

## Overview

The framework is organised into **five distinct layers** with strict, one-directional dependencies. No lower layer ever references a higher one.

```
┌──────────────────────────────────────────────────────────┐
│                     TEST LAYER                           │
│  NUnit tests + AppFixture + BaseTest                     │
│  (assertions only — no UI or API logic)                  │
└──────────────────────────┬───────────────────────────────┘
                           │ uses
┌──────────────────────────▼───────────────────────────────┐
│                   WORKFLOW LAYER                         │
│  ClaimWorkflow, PolicyWorkflow, WorkflowFactory          │
│  (orchestrates scenarios — no selectors, no XML)         │
└──────────────┬───────────────────────────┬───────────────┘
               │                           │
┌──────────────▼──────────┐  ┌─────────────▼───────────────┐
│      PAGES LAYER        │  │      SERVICES LAYER         │
│  Page Objects           │  │  D365SoapService            │
│  Step Pages             │  │  SoapEnvelopeBuilder        │
│  NavigationBar          │  │  ID365Service (interface)   │
└──────────────┬──────────┘  └─────────────┬───────────────┘
               │                           │
┌──────────────▼───────────────────────────▼───────────────┐
│                  INFRASTRUCTURE LAYER                    │
│  Domain Models, TestConfig, Builders, Mothers, Helpers   │
│  (no Playwright, no HTTP, no NUnit)                      │
└──────────────────────────────────────────────────────────┘
```

---

## Project Dependency Graph

```
PlaywrightGuidewire.Tests
  └── PlaywrightGuidewire.Workflows
        ├── PlaywrightGuidewire.Pages
        │     └── PlaywrightGuidewire.Infrastructure
        ├── PlaywrightGuidewire.Services
        │     └── PlaywrightGuidewire.Infrastructure
        └── PlaywrightGuidewire.Infrastructure
```

> **Rule:** Infrastructure has zero project references. Pages and Services both reference Infrastructure only. Workflows references Pages, Services, and Infrastructure. Tests references only Workflows and Infrastructure.

---

## Layer Responsibilities

### Infrastructure
- **Domain models** — `ClaimModel`, `PolicyModel`, `D365CaseModel` etc.
- **Result models** — `ClaimResult`, `PolicyResult`
- **Configuration** — `TestConfig`, `BrowserSettings`, `D365Settings`
- **Test data builders** — `ClaimBuilder`, `PolicyBuilder`
- **Test data mothers** — `ClaimMother`, `PolicyMother`
- **Cross-cutting helpers** — `RetryHelper`

### Pages
- One class per Guidewire screen or significant section
- **Step pages** for multi-step wizard forms — each step returns the next step as its return type, enforcing navigation order at compile time
- **Components** for reusable UI fragments (`NavigationBar`)
- **Extensions** for Playwright page helpers (`PageExtensions`)
- Contains zero business logic and zero assertions

### Services
- **`ID365Service`** — interface contract; tests and workflows depend only on this
- **`D365SoapService`** — implements the SOAP calls to D365 Organization Service
- **`SoapEnvelopeBuilder`** — constructs raw SOAP XML envelopes in isolation
- **`ServiceRegistration`** — registers HTTP client and D365 service into the DI container

### Workflows
- **`WorkflowFactory`** — singleton resolved from DI; creates workflow instances bound to a specific `IPage` at test call time
- **`ClaimWorkflow`** — logs in, drives the 4-step New Claim wizard, then syncs the result to D365
- **`PolicyWorkflow`** — logs in and reads policy data from the summary page
- All workflows return **domain result objects** (`ClaimResult`, `PolicyResult`), never page objects or raw strings

### Tests
- **`AppFixture`** — `[SetUpFixture]` that builds the DI container once for the entire test run
- **`BaseTest`** — abstract class extending `Microsoft.Playwright.NUnit.PageTest`; resolves `WorkflowFactory` and `BrowserSettings` from DI
- **Test classes** — `NewClaimTests`, `ClaimSearchTests`, `PolicyTests`; contain only `Assert` statements and calls to `Workflows.*`

---

## End-to-End Data Flow: Submit a New Claim

```
Test
 └─ Workflows.Claims(Page).CreateNewClaimAsync(claim)
       │
       ├─ [Pages] LoginPage.NavigateAsync()            → browser.goto(baseUrl)
       ├─ [Pages] LoginPage.LoginAsync()               → fill username/password, click submit
       ├─ [Pages] PolicySearchPage.StartNewClaimForPolicyAsync()
       │           → search policy → click New Claim
       │
       ├─ [Pages/Steps] ClaimBasicInfoStep.FillAndNextAsync()
       │           → fill claimant, coverage type, loss type → click Next
       │           → returns ClaimLossDetailsStep
       │
       ├─ [Pages/Steps] ClaimLossDetailsStep.FillAndNextAsync()
       │           → fill date, location, description, vehicle/property → click Next
       │           → returns ClaimCoveragesStep
       │
       ├─ [Pages/Steps] ClaimCoveragesStep.SelectCoverageAndNextAsync()
       │           → select coverage, acknowledge deductible → click Next
       │           → returns ClaimReviewStep
       │
       ├─ [Pages/Steps] ClaimReviewStep.SubmitAsync()
       │           → click Submit → returns ClaimSummaryPage
       │
       ├─ [Pages] ClaimSummaryPage.ReadSummaryAsync()
       │           → read claim number, status → returns ClaimResult
       │
       └─ [Services] D365SoapService.CreateCaseAsync()
                   → build SOAP envelope → POST to D365 → extract case ID
                   → ClaimResult.D365CaseId = caseId
                   → return ClaimResult to Test
```

---

## DI Container Composition

```
AppFixture.[OneTimeSetUp]
  ServiceCollection
    ├── TestConfig, TestSettings, D365Settings, BrowserSettings  (Singleton)
    ├── IHttpClientFactory  (via AddHttpClient)
    ├── ID365Service → D365SoapService  (Singleton)
    ├── WorkflowFactory  (Singleton)
    └── ILoggerFactory → ConsoleLogger  (Singleton)

Test.[SetUp]
  Workflows = Services.GetRequiredService<WorkflowFactory>()

Test body
  Workflows.Claims(Page)   ← IPage injected here, per-test
  Workflows.Policy(Page)
```

`IPage` is **not** registered in the DI container — it is Playwright-managed (one isolated instance per test via `PageTest`). `WorkflowFactory` acts as a factory that binds `IPage` to workflow instances at the point of use.

---

## Key Design Decisions

| Decision | Rationale |
|---|---|
| **Workflows return domain objects, not page objects** | Tests depend on business state (`ClaimResult.Status`), not on UI implementation details. Changing a page object does not break test assertions. |
| **Step pages use chained return types** | The compiler enforces wizard step order. `ClaimBasicInfoStep.FillAndNextAsync()` can only return `ClaimLossDetailsStep` — a wrong step ordering is a compile error, not a runtime failure. |
| **`IPage` injected at workflow call time, not at DI build time** | Playwright's `PageTest` creates a fresh browser context per test. Registering `IPage` in DI would require scoped lifetimes incompatible with NUnit's setup model. `WorkflowFactory.Claims(Page)` cleanly solves this. |
| **`ID365Service` interface** | Tests and workflows never reference `D365SoapService` directly. The SOAP implementation can be replaced with a stub for unit-level workflow tests without changing any test code. |
| **Builder + Mother for test data** | Builders provide flexible construction; Mothers provide readable, named presets (`ClaimMother.MinimalAutoLoss()`). Tests read as business scenarios, not data setup boilerplate. |
| **`RetryHelper` with exponential back-off** | D365 SOAP calls are prone to transient failures in test environments. Retry logic lives in Infrastructure so both Services and future layers can use it without duplication. |
| **No assertions in page objects** | Page objects are reusable across multiple workflows with different expected outcomes. Assertions belong exclusively in the test layer. |
