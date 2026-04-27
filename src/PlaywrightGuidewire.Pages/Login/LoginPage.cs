using Microsoft.Playwright;
using PlaywrightGuidewire.Pages.Common;
using PlaywrightGuidewire.Pages.Claims;
using PlaywrightGuidewire.Pages.Policy;

namespace PlaywrightGuidewire.Pages.Login;

public sealed class LoginPage : BasePage
{
    private const string UsernameSelector = "#username, [name='username'], [data-testid='username']";
    private const string PasswordSelector = "#password, [name='password'], [data-testid='password']";
    private const string LoginButtonSelector = "#submit, button[type='submit'], [data-testid='login-btn']";
    private const string ErrorMessageSelector = ".gw-error-message, [data-testid='login-error']";

    public LoginPage(IPage page) : base(page) { }

    public async Task<PolicySearchPage> LoginAsync(string username, string password)
    {
        await FillAsync(UsernameSelector, username);
        await FillAsync(PasswordSelector, password);
        await ClickAsync(LoginButtonSelector);
        await WaitForLoadingAsync();

        return new PolicySearchPage(Page);
    }

    public async Task<bool> HasLoginErrorAsync() =>
        await IsVisibleAsync(ErrorMessageSelector);

    public async Task<string> GetLoginErrorMessageAsync() =>
        await GetTextAsync(ErrorMessageSelector);

    /// <summary>
    /// Navigates to the Guidewire login page and waits for it to be ready.
    /// </summary>
    public static async Task<LoginPage> NavigateAsync(IPage page, string baseUrl)
    {
        await page.GotoAsync(baseUrl, new PageGotoOptions
        {
            WaitUntil = WaitUntilState.NetworkIdle
        });
        return new LoginPage(page);
    }
}
