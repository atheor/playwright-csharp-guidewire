# Page Object Model

The Page Object Model (POM) is the foundational pattern of the Pages layer. Every Guidewire screen is represented by a dedicated C# class that encapsulates all interaction with that screen.

---

## Core Principles

### 1. Encapsulate Selectors
CSS selectors, IDs, and XPath expressions are private constants inside the page class. No selector string ever appears in a test or workflow.

```csharp
// Inside ClaimBasicInfoStep — NOT in tests or workflows
private const string PolicyNumberInputSelector  = "[data-testid='policy-number'], #PolicyNumber";
private const string CoverageTypeSelectSelector = "[data-testid='coverage-type'], #CoverageType";
```

When the UI changes, selectors are updated in exactly one place.

### 2. Expose Intent, Not Mechanics
Page methods are named after what the user is doing, not what UI operations are performed:

```csharp
// Good — expresses intent
await claimBasicInfoStep.FillAndNextAsync(claim);

// Bad — leaks implementation detail
await page.FillAsync("#FirstName", "John");
await page.FillAsync("#LastName", "Doe");
await page.ClickAsync("[data-testid='next-btn']");
```

### 3. Return the Next Page
Navigation methods return the page/step that is rendered after the action. This makes the interaction model explicit and eliminates null reference errors:

```csharp
// The return type documents what the app navigates to
PolicySearchPage policySearch = await loginPage.LoginAsync(user, pass);
ClaimBasicInfoStep step1      = await policySearch.StartNewClaimForPolicyAsync(policyNumber);
```

If the page is changed to navigate somewhere else post-login, the compiler immediately surfaces that the return type needs updating.

### 4. No Assertions in Page Objects
Page objects contain zero `Assert.*` calls. They only interact with the UI and return domain objects or other page objects. Assertions belong exclusively in test classes.

---

## BasePage

All pages extend `BasePage`, which wraps `IPage` and standardises all low-level Playwright calls.

```csharp
public abstract class BasePage
{
    protected readonly IPage Page;

    // All protected helpers call WaitForLoadingAsync() implicitly
    protected async Task ClickAsync(string selector)
    protected async Task FillAsync(string selector, string value)
    protected async Task SelectOptionAsync(string selector, string value)
    protected async Task<string> GetTextAsync(string selector)
    protected async Task<bool> IsVisibleAsync(string selector)
    protected async Task WaitForLoadingAsync()
}
```

Benefits:
- If Guidewire's loading indicator selector changes, it is updated once in `BasePage`
- Retry-on-stale-element logic can be added centrally if needed
- All pages behave consistently

---

## Adding a New Page

See [Adding a Page](../extending/adding-a-page.md) for a step-by-step walkthrough.

---

## Dual-Selector Strategy

Guidewire's HTML mixes stable `data-testid` attributes (added in newer versions) with legacy generated IDs. To support both:

```csharp
private const string SubmitButtonSelector = "[data-testid='submit-claim'], #SubmitButton";
```

`IPage.Locator()` accepts multiple selectors separated by commas and matches the first one found. As selectors are migrated to `data-testid`, only the constant needs updating — no other code changes.

---

## Example: Full Page Object

```csharp
public class ClaimSummaryPage : BasePage
{
    // Selectors — private, centralised
    private const string ClaimNumberSelector = "[data-testid='claim-number'], .gw-ClaimNumber";
    private const string StatusSelector      = "[data-testid='claim-status'], .gw-ClaimStatus";
    private const string AssignedToSelector  = "[data-testid='assigned-to'],  .gw-AssignedTo";

    public ClaimSummaryPage(IPage page) : base(page) { }

    // Domain-returning read methods
    public Task<string> GetClaimNumberAsync() => GetTextAsync(ClaimNumberSelector);
    public Task<string> GetStatusAsync()       => GetTextAsync(StatusSelector);
    public Task<string> GetAssignedToAsync()   => GetTextAsync(AssignedToSelector);

    // Composite method returning a domain model — no raw strings in the caller
    public async Task<ClaimResult> ReadSummaryAsync()
    {
        return new ClaimResult
        {
            ClaimNumber = await GetClaimNumberAsync(),
            Status      = Enum.Parse<ClaimStatus>(await GetStatusAsync(), ignoreCase: true),
            AssignedTo  = await GetAssignedToAsync(),
            CreatedDate = DateTime.UtcNow
        };
    }
}
```
