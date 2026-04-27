# Adding a Page

This guide walks through adding a new page object to the Pages layer. Follow these steps whenever a new Guidewire screen needs to be automated.

---

## Step 1: Identify the Screen Type

Determine which base class to use:

| Screen type | Base class |
|---|---|
| A regular, non-wizard screen | `BasePage` |
| A step inside a wizard | `BaseStepPage` |

---

## Step 2: Choose the Folder

Place the new file in the correct sub-folder under `PlaywrightGuidewire.Pages/`:

```
PlaywrightGuidewire.Pages/
├── Claims/
│   ├── Steps/       ← wizard step pages
│   └── *.cs         ← claim summary, search
├── Policy/          ← policy summary, search
├── Login/
└── Common/
    └── Components/  ← reusable UI components (nav bar, modals)
```

Create a new sub-folder if the new screen belongs to a new functional area.

---

## Step 3: Create the File

### For a standard page (extends BasePage)

```csharp
// src/PlaywrightGuidewire.Pages/Claims/ClaimNotesPage.cs

using Microsoft.Playwright;

namespace PlaywrightGuidewire.Pages.Claims;

public class ClaimNotesPage : BasePage
{
    // 1. Declare all selectors as private constants
    private const string AddNoteButtonSelector = "[data-testid='add-note'], #AddNoteButton";
    private const string NoteTextSelector      = "[data-testid='note-text'], #NoteText";
    private const string SaveNoteButtonSelector = "[data-testid='save-note'], #SaveNoteButton";
    private const string NoteListSelector      = "[data-testid='note-list'], .gw-NoteList";

    public ClaimNotesPage(IPage page) : base(page) { }

    // 2. Define public, intent-revealing methods
    public async Task AddNoteAsync(string noteText)
    {
        await ClickAsync(AddNoteButtonSelector);
        await FillAsync(NoteTextSelector, noteText);
        await ClickAsync(SaveNoteButtonSelector);
        await WaitForLoadingAsync();
    }

    public async Task<IReadOnlyList<string>> GetAllNotesAsync()
    {
        var elements = await Page.QuerySelectorAllAsync(NoteListSelector);
        var texts = new List<string>();
        foreach (var el in elements)
            texts.Add(await el.InnerTextAsync() ?? string.Empty);
        return texts.AsReadOnly();
    }
}
```

### For a wizard step page (extends BaseStepPage)

```csharp
// src/PlaywrightGuidewire.Pages/Claims/Steps/ClaimContactsStep.cs

using Microsoft.Playwright;
using PlaywrightGuidewire.Infrastructure.Models.Claims;

namespace PlaywrightGuidewire.Pages.Claims.Steps;

public class ClaimContactsStep : BaseStepPage, IClaimStep
{
    private const string ContactNameSelector  = "[data-testid='contact-name'],  #ContactName";
    private const string ContactRoleSelector  = "[data-testid='contact-role'],  #ContactRole";
    private const string ContactPhoneSelector = "[data-testid='contact-phone'], #ContactPhone";

    public ClaimContactsStep(IPage page) : base(page) { }

    // Return the NEXT step type — this enforces step order at compile time
    public async Task<ClaimReviewStep> FillAndNextAsync(ClaimModel claim)
    {
        await FillAsync(ContactNameSelector, $"{claim.Claimant.FirstName} {claim.Claimant.LastName}");
        await SelectOptionAsync(ContactRoleSelector, "Claimant");
        await FillAsync(ContactPhoneSelector, claim.Claimant.Phone);

        await ClickNextAsync();
        return new ClaimReviewStep(Page);
    }
}
```

---

## Step 4: Update the Calling Page or Step

Update the page or step that navigates **to** your new page so it returns the new type:

```csharp
// Before:
public async Task<ClaimReviewStep> SelectCoverageAndNextAsync(string coverageCode)
{
    // ...
    await ClickNextAsync();
    return new ClaimReviewStep(Page);
}

// After (inserting ClaimContactsStep between Coverages and Review):
public async Task<ClaimContactsStep> SelectCoverageAndNextAsync(string coverageCode)
{
    // ...
    await ClickNextAsync();
    return new ClaimContactsStep(Page);  // ← new return type
}
```

The compiler will now surface anywhere that expected a `ClaimReviewStep` and needs to be updated.

---

## Step 5: Update Workflows

Update any workflow that drives through the affected wizard chain:

```csharp
// In ClaimWorkflow.CreateNewClaimAsync():
var step3 = await step2.FillAndNextAsync(claim);
var step4 = await step3.SelectCoverageAndNextAsync(coverageCode);
var step5 = await step4.FillAndNextAsync(claim);  // ← new contacts step
var summary = await step5.SubmitAsync();
```

---

## Selector Guidelines

| Priority | Selector type | Example |
|---|---|---|
| 1 (preferred) | `data-testid` | `[data-testid='policy-number']` |
| 2 (fallback) | CSS ID | `#PolicyNumber` |
| 3 (last resort) | CSS class | `.gw-PolicyNumber` |

Always use the dual-selector fallback pattern when `data-testid` is not available:

```csharp
private const string MySelector = "[data-testid='my-field'], #MyFieldId";
```

---

## Checklist

- [ ] Selector constants are `private const string`, not inline strings
- [ ] Public methods express user intent, not UI mechanics
- [ ] Navigation methods return the next page type
- [ ] No `Assert.*` calls inside the page class
- [ ] `WaitForLoadingAsync()` is called after state-changing actions
