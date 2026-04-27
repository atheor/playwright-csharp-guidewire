# Step Page Pattern

The Step Page pattern is a specialisation of the Page Object Model designed for **multi-step wizard forms**. Guidewire applications are heavily wizard-driven (New Claim, New Policy, Endorsement, etc.), making this one of the most important patterns in the framework.

---

## The Problem It Solves

A typical wizard has 4–8 sequential steps. The naïve approach puts all step interactions in a single class:

```csharp
// Anti-pattern: one class for all steps
public class ClaimWizard
{
    public async Task FillStep1Async(ClaimModel claim) { ... }
    public async Task FillStep2Async(ClaimModel claim) { ... }
    public async Task FillStep3Async(string coverageCode) { ... }
    public async Task SubmitAsync() { ... }
}
```

Problems with this approach:
- Steps can be called in any order — nothing prevents `FillStep3Async()` before `FillStep1Async()`
- Partial completion has no type-safe representation
- Adding a step mid-wizard requires changes in multiple places

---

## The Solution: Chained Return Types

Each wizard step is a **separate class**. Each step's `FillAndNextAsync()` method returns the **next step type**:

```
ClaimBasicInfoStep
  └─ .FillAndNextAsync(claim)        → ClaimLossDetailsStep
        └─ .FillAndNextAsync(claim)  → ClaimCoveragesStep
              └─ .SelectCoverageAndNextAsync(code)  → ClaimReviewStep
                    └─ .SubmitAsync() → ClaimSummaryPage
```

The chain is compile-time-enforced. You cannot call `SubmitAsync()` without having first created a `ClaimReviewStep`, which requires having gone through all prior steps.

---

## IClaimStep Marker Interface

All step classes implement the empty marker interface `IClaimStep`. This serves two purposes:
1. Documents intent — any class implementing `IClaimStep` is a wizard step
2. Enables polymorphic handling if needed (e.g., collecting validation messages across any step)

```csharp
public interface IClaimStep { }

public class ClaimBasicInfoStep : BaseStepPage, IClaimStep { ... }
public class ClaimLossDetailsStep : BaseStepPage, IClaimStep { ... }
```

---

## BaseStepPage

Step pages extend `BaseStepPage`, which extends `BasePage` and adds wizard navigation helpers:

```csharp
public abstract class BaseStepPage : BasePage
{
    protected async Task ClickNextAsync()         // Clicks "Next" button, waits for navigation
    protected async Task ClickPreviousAsync()     // Clicks "Previous"
    protected async Task ClickFinishAsync()       // Clicks "Finish" (final step)

    // Returns all validation messages currently displayed on the step
    public async Task<IReadOnlyList<string>> GetValidationMessagesAsync()

    // Returns the current step indicator text (e.g. "Step 2 of 4")
    public async Task<string> GetStepIndicatorAsync()
}
```

---

## Step Class Anatomy

```csharp
public class ClaimLossDetailsStep : BaseStepPage, IClaimStep
{
    // Selectors
    private const string LossDateSelector        = "[data-testid='loss-date'],     #LossDate";
    private const string LossLocationSelector    = "[data-testid='loss-location'], #LossLocation";
    private const string LossDescriptionSelector = "[data-testid='loss-description'], #LossDescription";

    public ClaimLossDetailsStep(IPage page) : base(page) { }

    // Fill all fields for this step and advance to step 3
    public async Task<ClaimCoveragesStep> FillAndNextAsync(ClaimModel claim)
    {
        await FillAsync(LossDateSelector, claim.LossDate.ToString("MM/dd/yyyy"));
        await FillAsync(LossLocationSelector, claim.LossLocation);
        await FillAsync(LossDescriptionSelector, claim.LossDescription);

        // Conditionally fill sub-sections based on claim type
        if (claim.Vehicle is not null)
            await FillVehicleInfoAsync(claim.Vehicle);
        if (claim.Property is not null)
            await FillPropertyInfoAsync(claim.Property);

        await ClickNextAsync();
        return new ClaimCoveragesStep(Page);  // ← Returns the next step
    }

    private async Task FillVehicleInfoAsync(VehicleInfo v) { ... }
    private async Task FillPropertyInfoAsync(PropertyInfo p) { ... }
}
```

---

## Conditional Branching

When a step has different fields depending on coverage type or loss type, the branching is handled inside the step's `FillAndNextAsync()` using the claim model as input. The caller never needs conditional logic — it just passes the full `ClaimModel` and the step fills only the relevant fields.

---

## Usage in Workflows

```csharp
// Perfectly readable narrative in ClaimWorkflow
var step1 = await policySearchPage.StartNewClaimForPolicyAsync(claim.PolicyNumber);
var step2 = await step1.FillAndNextAsync(claim);
var step3 = await step2.FillAndNextAsync(claim);
var step4 = await step3.SelectCoverageAndNextAsync(coverageCode);
var summary = await step4.SubmitAsync();
var result = await summary.ReadSummaryAsync();
```

---

## Adding a New Wizard

See [Adding a Page](../extending/adding-a-page.md) for how to create a new step page and wire it into a chain.
