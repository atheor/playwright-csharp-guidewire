using Microsoft.Playwright;
using PlaywrightGuidewire.Pages.Claims.Steps;
using PlaywrightGuidewire.Pages.Common;

namespace PlaywrightGuidewire.Pages.Policy;

public sealed class PolicySearchPage : BasePage
{
    private const string PolicySearchInputSelector = "[data-testid='policy-search-input'], #PolicySearch_PolicyNumber";
    private const string SearchButtonSelector = "[data-testid='search-btn'], button:has-text('Search')";
    private const string NewClaimButtonSelector = "[data-testid='new-claim-btn'], button:has-text('New Claim')";
    private const string SearchResultRowSelector = "[data-testid='policy-search-result-row'], .gw-list-row";
    private const string NoResultsMessageSelector = "[data-testid='no-results'], .gw-no-results";

    public PolicySearchPage(IPage page) : base(page) { }

    /// <summary>
    /// Searches for a policy and selects the first result, then starts a new claim.
    /// Returns the first step of the New Claim wizard.
    /// </summary>
    public async Task<ClaimBasicInfoStep> StartNewClaimForPolicyAsync(string policyNumber)
    {
        await SearchForPolicyAsync(policyNumber);
        await SelectFirstSearchResultAsync();
        await ClickAsync(NewClaimButtonSelector);
        await WaitForLoadingAsync();

        return new ClaimBasicInfoStep(Page);
    }

    public async Task SearchForPolicyAsync(string policyNumber)
    {
        await FillAsync(PolicySearchInputSelector, policyNumber);
        await ClickAsync(SearchButtonSelector);
        await WaitForLoadingAsync();
    }

    public async Task<bool> HasResultsAsync() =>
        await IsVisibleAsync(SearchResultRowSelector);

    public async Task<bool> HasNoResultsAsync() =>
        await IsVisibleAsync(NoResultsMessageSelector);

    public async Task SelectFirstSearchResultAsync() =>
        await ClickAsync($"{SearchResultRowSelector}:first-child");
}
