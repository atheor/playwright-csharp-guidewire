using Microsoft.Playwright;

namespace PlaywrightGuidewire.Pages.Common.Components;

/// <summary>
/// Encapsulates the Guidewire top navigation bar (Desktop/My Work links).
/// </summary>
public sealed class NavigationBar
{
    private readonly IPage _page;

    private const string DesktopMenuSelector = "[data-testid='nav-desktop'], a:has-text('Desktop')";
    private const string ClaimsMenuSelector = "[data-testid='nav-claims'], a:has-text('Claims')";
    private const string PolicyMenuSelector = "[data-testid='nav-policy'], a:has-text('Policy')";
    private const string UserMenuSelector = "[data-testid='nav-user-menu'], .gw-user-menu";

    public NavigationBar(IPage page)
    {
        _page = page;
    }

    public async Task GoToDesktopAsync()
    {
        await _page.ClickAsync(DesktopMenuSelector);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async Task GoToClaimsMenuAsync()
    {
        await _page.ClickAsync(ClaimsMenuSelector);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async Task GoToPolicyMenuAsync()
    {
        await _page.ClickAsync(PolicyMenuSelector);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async Task LogoutAsync()
    {
        await _page.ClickAsync(UserMenuSelector);
        await _page.ClickAsync("[data-testid='logout-button'], a:has-text('Logout')");
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async Task<string> GetLoggedInUsernameAsync() =>
        await _page.InnerTextAsync("[data-testid='logged-in-user'], .gw-current-user");
}
