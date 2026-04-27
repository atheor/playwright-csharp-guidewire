using Microsoft.Playwright;
using PlaywrightGuidewire.Pages.Extensions;

namespace PlaywrightGuidewire.Pages.Common;

/// <summary>
/// Base class for all page objects. Wraps IPage and provides
/// common Guidewire UI interactions.
/// </summary>
public abstract class BasePage
{
    protected readonly IPage Page;

    protected BasePage(IPage page)
    {
        Page = page;
    }

    protected ILocator Locator(string selector) => Page.Locator(selector);

    protected async Task ClickAsync(string selector) =>
        await Page.ClickAsync(selector);

    protected async Task FillAsync(string selector, string value) =>
        await Page.FillAsync(selector, value);

    protected async Task SelectOptionAsync(string selector, string value) =>
        await Page.SelectOptionAsync(selector, value);

    protected async Task WaitForLoadingAsync() =>
        await Page.WaitForLoadingToCompleteAsync();

    protected async Task WaitForSelectorAsync(string selector) =>
        await Page.WaitForSelectorAsync(selector);

    /// <summary>
    /// Clicks a Guidewire toolbar button by its visible label text.
    /// </summary>
    protected async Task ClickToolbarButtonAsync(string buttonText) =>
        await Page.ClickAsync($"[data-testid='toolbar'] button:has-text('{buttonText}')");

    /// <summary>
    /// Clicks a Guidewire screen-level button by visible label text.
    /// </summary>
    protected async Task ClickButtonAsync(string buttonText) =>
        await Page.ClickAsync($"button:has-text('{buttonText}')");

    protected async Task<string> GetTextAsync(string selector) =>
        await Page.InnerTextAsync(selector);

    protected async Task<bool> IsVisibleAsync(string selector) =>
        await Page.IsElementVisibleAsync(selector);
}
