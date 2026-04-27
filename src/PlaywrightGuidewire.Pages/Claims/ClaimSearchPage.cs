using Microsoft.Playwright;
using PlaywrightGuidewire.Infrastructure.Models.Claims;
using PlaywrightGuidewire.Pages.Common;

namespace PlaywrightGuidewire.Pages.Claims;

public sealed class ClaimSearchPage : BasePage
{
    private const string ClaimNumberInputSelector = "[data-testid='claim-number-input'], #ClaimSearch_ClaimNumber";
    private const string PolicyNumberInputSelector = "[data-testid='policy-number-input'], #ClaimSearch_PolicyNumber";
    private const string ClaimantNameInputSelector = "[data-testid='claimant-name-input'], #ClaimSearch_ClaimantName";
    private const string StatusFilterSelector = "[data-testid='status-filter'], #ClaimSearch_Status";
    private const string SearchButtonSelector = "[data-testid='search-btn'], button:has-text('Search')";
    private const string ResetButtonSelector = "[data-testid='reset-btn'], button:has-text('Reset')";
    private const string SearchResultRowSelector = "[data-testid='claim-search-result-row'], .gw-claim-list-row";
    private const string NoResultsSelector = "[data-testid='no-results-message'], .gw-no-results";

    public ClaimSearchPage(IPage page) : base(page) { }

    public async Task<ClaimSearchPage> SearchByClaimNumberAsync(string claimNumber)
    {
        await FillAsync(ClaimNumberInputSelector, claimNumber);
        await ClickAsync(SearchButtonSelector);
        await WaitForLoadingAsync();
        return this;
    }

    public async Task<ClaimSearchPage> SearchByPolicyNumberAsync(string policyNumber)
    {
        await FillAsync(PolicyNumberInputSelector, policyNumber);
        await ClickAsync(SearchButtonSelector);
        await WaitForLoadingAsync();
        return this;
    }

    public async Task<ClaimSearchPage> SearchByClaimantNameAsync(string claimantName)
    {
        await FillAsync(ClaimantNameInputSelector, claimantName);
        await ClickAsync(SearchButtonSelector);
        await WaitForLoadingAsync();
        return this;
    }

    public async Task<ClaimSummaryPage> SelectClaimAsync(string claimNumber)
    {
        await ClickAsync($"[data-testid='claim-row-{claimNumber}'], a:has-text('{claimNumber}')");
        await WaitForLoadingAsync();
        return new ClaimSummaryPage(Page);
    }

    public async Task<bool> HasResultsAsync() =>
        await IsVisibleAsync(SearchResultRowSelector);

    public async Task<bool> HasNoResultsAsync() =>
        await IsVisibleAsync(NoResultsSelector);

    public async Task<int> GetResultCountAsync()
    {
        var rows = Page.Locator(SearchResultRowSelector);
        return await rows.CountAsync();
    }

    public async Task ResetSearchAsync()
    {
        await ClickAsync(ResetButtonSelector);
        await WaitForLoadingAsync();
    }
}
