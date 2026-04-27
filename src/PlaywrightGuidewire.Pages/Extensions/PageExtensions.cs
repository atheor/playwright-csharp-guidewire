using Microsoft.Playwright;

namespace PlaywrightGuidewire.Pages.Extensions;

public static class PageExtensions
{
    public static async Task FillAndTabAsync(this IPage page, string selector, string value)
    {
        await page.FillAsync(selector, value);
        await page.PressAsync(selector, "Tab");
    }

    public static async Task SelectAndWaitAsync(this IPage page, string selector, string value, int waitMs = 500)
    {
        await page.SelectOptionAsync(selector, value);
        await page.WaitForTimeoutAsync(waitMs);
    }

    public static async Task ClickAndWaitForNavigationAsync(this IPage page, string selector)
    {
        await Task.WhenAll(
            page.WaitForNavigationAsync(new PageWaitForNavigationOptions
            {
                WaitUntil = WaitUntilState.NetworkIdle
            }),
            page.ClickAsync(selector)
        );
    }

    public static async Task<bool> IsElementVisibleAsync(this IPage page, string selector, int timeoutMs = 3000)
    {
        try
        {
            await page.WaitForSelectorAsync(selector, new PageWaitForSelectorOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = timeoutMs
            });
            return true;
        }
        catch (TimeoutException)
        {
            return false;
        }
    }

    public static async Task WaitForLoadingToCompleteAsync(this IPage page, int timeoutMs = 30000)
    {
        // Guidewire renders a loading mask during navigation; wait for it to disappear
        var loadingMask = page.Locator(".gw-loading-indicator, [data-testid='loading-mask']");
        try
        {
            await loadingMask.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Hidden,
                Timeout = timeoutMs
            });
        }
        catch (TimeoutException)
        {
            // Loading mask may not be present; proceed
        }
    }

    public static async Task ScrollIntoViewAndClickAsync(this IPage page, string selector)
    {
        var element = page.Locator(selector);
        await element.ScrollIntoViewIfNeededAsync();
        await element.ClickAsync();
    }
}
