# Pages Layer

**Project:** `PlaywrightGuidewire.Pages`

The Pages layer contains all interactions with the Guidewire web UI. It references `PlaywrightGuidewire.Infrastructure` (for domain models) and `Microsoft.Playwright`. No other project references are permitted here.

---

## Responsibilities

- Encapsulate every Guidewire screen behind a typed C# class
- Expose meaningful, domain-oriented methods (`FillAndNextAsync(claim)`, not `ClickElement("button#next")`)
- Implement the **chained step page pattern** for wizard forms
- Contain zero assertions and zero business logic

---

## Folder Structure

```
PlaywrightGuidewire.Pages/
├── Common/
│   ├── BasePage.cs                  ← Abstract base for all pages
│   ├── BaseStepPage.cs              ← Abstract base for wizard step pages
│   └── Components/
│       └── NavigationBar.cs         ← Top nav bar component
├── Extensions/
│   └── PageExtensions.cs            ← Playwright IPage extension methods
├── Login/
│   └── LoginPage.cs                 ← Login screen
├── Policy/
│   ├── PolicySearchPage.cs          ← Policy search screen
│   └── PolicySummaryPage.cs         ← Policy detail/summary screen
└── Claims/
    ├── Steps/
    │   ├── IClaimStep.cs            ← Marker interface for all claim steps
    │   ├── ClaimBasicInfoStep.cs    ← Step 1: claimant + loss type
    │   ├── ClaimLossDetailsStep.cs  ← Step 2: date, location, vehicle/property
    │   ├── ClaimCoveragesStep.cs    ← Step 3: coverage selection
    │   └── ClaimReviewStep.cs       ← Step 4: review and submit
    ├── ClaimSummaryPage.cs          ← Claim detail/summary after submission
    └── ClaimSearchPage.cs           ← Claim search screen
```

---

## Base Classes

### BasePage

All page objects extend `BasePage`. It wraps `IPage` and exposes protected helpers that map to Guidewire-specific interaction patterns.

```csharp
public abstract class BasePage
{
    protected readonly IPage Page;

    protected async Task ClickAsync(string selector)
    protected async Task FillAsync(string selector, string value)
    protected async Task SelectOptionAsync(string selector, string value)
    protected async Task WaitForLoadingAsync()          // waits for GW loading mask
    protected async Task ClickToolbarButtonAsync(string buttonText)
    protected async Task ClickButtonAsync(string buttonText)
    protected async Task<string> GetTextAsync(string selector)
    protected async Task<bool> IsVisibleAsync(string selector)
}
```

### BaseStepPage

Wizard step pages extend `BaseStepPage`, which adds navigation helpers for multi-step forms.

```csharp
public abstract class BaseStepPage : BasePage
{
    protected async Task ClickNextAsync()
    protected async Task ClickPreviousAsync()
    protected async Task ClickFinishAsync()
    public async Task<IReadOnlyList<string>> GetValidationMessagesAsync()
    public async Task<string> GetStepIndicatorAsync()
}
```

---

## Selector Strategy

Selectors use a dual-selector pattern to support both `data-testid` attributes (preferred, stable) and legacy Guidewire ID selectors (fallback):

```csharp
private const string PolicySearchInputSelector =
    "[data-testid='policy-search-input'], #PolicySearch_PolicyNumber";
```

This means:
- If the application has `data-testid` attributes, those are matched first
- If not, the legacy CSS ID selector is used as a fallback
- Updating selectors is a single-line change per field

---

## The Chained Step Page Pattern

Guidewire wizards are multi-step forms where each screen is functionally distinct. The framework models each step as a **separate class** whose `FillAndNextAsync()` method returns the **next step's type**:

```
ClaimBasicInfoStep
  └─ FillAndNextAsync(claim) → ClaimLossDetailsStep
        └─ FillAndNextAsync(claim) → ClaimCoveragesStep
              └─ SelectCoverageAndNextAsync(...) → ClaimReviewStep
                    └─ SubmitAsync() → ClaimSummaryPage
```

This provides:
- **Compile-time enforcement** of step order — calling steps out of sequence is a type error
- **Readable workflow code** — the chain reads like a narrative
- **Isolated testability** — individual steps can be tested independently by constructing them with an `IPage`

For a deeper explanation, see [Step Page Pattern](../patterns/step-page-pattern.md).

---

## Login Page

`LoginPage` is the entry point for all tests. It provides a static factory method for navigation:

```csharp
// Navigate and get a LoginPage instance
var loginPage = await LoginPage.NavigateAsync(page, baseUrl);

// Login and receive the next page (PolicySearchPage)
var policySearchPage = await loginPage.LoginAsync(username, password);
```

Login always returns a `PolicySearchPage` because that is Guidewire's post-login destination.

---

## Policy Pages

### PolicySearchPage
Provides policy search and navigation to the New Claim wizard:

```csharp
// Combined search + select + click New Claim → returns first wizard step
var step1 = await policySearchPage.StartNewClaimForPolicyAsync("PA-100001");

// Or search independently
await policySearchPage.SearchForPolicyAsync("PA-100001");
bool hasResults = await policySearchPage.HasResultsAsync();
await policySearchPage.SelectFirstSearchResultAsync();
```

### PolicySummaryPage
Reads the policy summary screen and returns a `PolicyResult`:

```csharp
var result = await policySummaryPage.ReadSummaryAsync();
// result.PolicyNumber, result.Status, result.EffectiveDate, etc.
```

---

## Claim Pages

### Claim Wizard Steps (Steps/)

See [Step Page Pattern](../patterns/step-page-pattern.md) for the full explanation. Quick reference:

| Class | Step | Key Method | Returns |
|---|---|---|---|
| `ClaimBasicInfoStep` | 1 | `FillAndNextAsync(claim)` | `ClaimLossDetailsStep` |
| `ClaimLossDetailsStep` | 2 | `FillAndNextAsync(claim)` | `ClaimCoveragesStep` |
| `ClaimCoveragesStep` | 3 | `SelectCoverageAndNextAsync(code)` | `ClaimReviewStep` |
| `ClaimReviewStep` | 4 | `SubmitAsync()` | `ClaimSummaryPage` |

### ClaimSummaryPage
Reads the claim summary after successful submission:

```csharp
var result = await claimSummaryPage.ReadSummaryAsync();
// result.ClaimNumber, result.Status, result.AssignedTo, result.CreatedDate
```

### ClaimSearchPage
Supports multiple search strategies:

```csharp
await claimSearchPage.SearchByClaimNumberAsync("CLM-00001");
await claimSearchPage.SearchByPolicyNumberAsync("PA-100001");
await claimSearchPage.SearchByClaimantNameAsync("Alice Johnson");

int count = await claimSearchPage.GetResultCountAsync();
var summaryPage = await claimSearchPage.SelectClaimAsync("CLM-00001");
```

---

## Components

### NavigationBar
Encapsulates the Guidewire top navigation bar. Injected or instantiated with an `IPage`:

```csharp
var nav = new NavigationBar(page);
await nav.GoToClaimsMenuAsync();
await nav.GoToPolicyMenuAsync();
await nav.LogoutAsync();
string user = await nav.GetLoggedInUsernameAsync();
```

---

## PageExtensions

`PageExtensions` provides Guidewire-specific helpers as `IPage` extension methods:

| Method | Purpose |
|---|---|
| `FillAndTabAsync(selector, value)` | Fill a field and press Tab (triggers GW validation) |
| `SelectAndWaitAsync(selector, value, ms)` | Select option and wait for dynamic content to load |
| `IsElementVisibleAsync(selector, timeout)` | Safe visibility check — returns `false` on timeout |
| `WaitForLoadingToCompleteAsync(timeout)` | Waits for the Guidewire loading mask to disappear |
| `ScrollIntoViewAndClickAsync(selector)` | Scrolls element into view before clicking |
