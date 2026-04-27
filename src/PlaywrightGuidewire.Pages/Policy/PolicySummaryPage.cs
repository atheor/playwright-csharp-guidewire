using Microsoft.Playwright;
using PlaywrightGuidewire.Infrastructure.Models.Policy;
using PlaywrightGuidewire.Pages.Common;

namespace PlaywrightGuidewire.Pages.Policy;

public sealed class PolicySummaryPage : BasePage
{
    private const string PolicyNumberSelector = "[data-testid='policy-number'], #PolicySummary_PolicyNumber";
    private const string PolicyStatusSelector = "[data-testid='policy-status'], #PolicySummary_Status";
    private const string PolicyHolderSelector = "[data-testid='policy-holder-name'], #PolicySummary_HolderName";
    private const string EffectiveDateSelector = "[data-testid='effective-date'], #PolicySummary_EffectiveDate";
    private const string ExpirationDateSelector = "[data-testid='expiration-date'], #PolicySummary_ExpirationDate";
    private const string NewClaimButtonSelector = "[data-testid='new-claim-btn'], button:has-text('New Claim')";

    public PolicySummaryPage(IPage page) : base(page) { }

    public async Task<string> GetPolicyNumberAsync() =>
        await GetTextAsync(PolicyNumberSelector);

    public async Task<string> GetStatusAsync() =>
        await GetTextAsync(PolicyStatusSelector);

    public async Task<string> GetPolicyHolderNameAsync() =>
        await GetTextAsync(PolicyHolderSelector);

    public async Task<string> GetEffectiveDateAsync() =>
        await GetTextAsync(EffectiveDateSelector);

    public async Task<string> GetExpirationDateAsync() =>
        await GetTextAsync(ExpirationDateSelector);

    public async Task<PolicyResult> ReadSummaryAsync()
    {
        var statusText = await GetStatusAsync();

        return new PolicyResult
        {
            PolicyNumber = await GetPolicyNumberAsync(),
            Status = Enum.TryParse<PolicyStatus>(statusText, out var status) ? status : PolicyStatus.Draft,
            EffectiveDate = DateTime.Parse(await GetEffectiveDateAsync()),
            ExpirationDate = DateTime.Parse(await GetExpirationDateAsync())
        };
    }
}
