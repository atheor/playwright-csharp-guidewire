using Microsoft.Playwright;

namespace PlaywrightGuidewire.Pages.Common;

/// <summary>
/// Base class for wizard step pages. Enforces the chained-step contract
/// by providing common step navigation helpers.
/// </summary>
public abstract class BaseStepPage : BasePage
{
    protected BaseStepPage(IPage page) : base(page) { }

    /// <summary>
    /// Clicks the "Next" button and waits for the next step to load.
    /// </summary>
    protected async Task ClickNextAsync()
    {
        await ClickButtonAsync("Next");
        await WaitForLoadingAsync();
    }

    /// <summary>
    /// Clicks the "Previous" button and waits for the previous step to load.
    /// </summary>
    protected async Task ClickPreviousAsync()
    {
        await ClickButtonAsync("Previous");
        await WaitForLoadingAsync();
    }

    /// <summary>
    /// Clicks "Finish" or "Submit" to complete the wizard.
    /// </summary>
    protected async Task ClickFinishAsync()
    {
        await ClickButtonAsync("Finish");
        await WaitForLoadingAsync();
    }

    /// <summary>
    /// Returns the validation messages currently displayed on the step.
    /// </summary>
    public async Task<IReadOnlyList<string>> GetValidationMessagesAsync()
    {
        var messages = await Page
            .Locator(".gw-validation-message, [data-testid='validation-error']")
            .AllInnerTextsAsync();
        return messages;
    }

    /// <summary>
    /// Returns the current step indicator text (e.g. "Step 2 of 4").
    /// </summary>
    public async Task<string> GetStepIndicatorAsync() =>
        await Page.InnerTextAsync(".gw-wizard-step-indicator, [data-testid='step-indicator']");
}
