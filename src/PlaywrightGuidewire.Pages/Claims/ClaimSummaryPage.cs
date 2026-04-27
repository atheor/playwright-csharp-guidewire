using Microsoft.Playwright;
using PlaywrightGuidewire.Infrastructure.Models.Claims;
using PlaywrightGuidewire.Pages.Common;

namespace PlaywrightGuidewire.Pages.Claims;

public sealed class ClaimSummaryPage : BasePage
{
    private const string ClaimNumberSelector = "[data-testid='claim-number'], #ClaimSummary_ClaimNumber";
    private const string ClaimStatusSelector = "[data-testid='claim-status'], #ClaimSummary_Status";
    private const string AssignedToSelector = "[data-testid='assigned-to'], #ClaimSummary_AssignedTo";
    private const string PolicyNumberSelector = "[data-testid='policy-number'], #ClaimSummary_PolicyNumber";
    private const string CreatedDateSelector = "[data-testid='created-date'], #ClaimSummary_CreatedDate";
    private const string SuccessBannerSelector = "[data-testid='success-banner'], .gw-success-message";

    public ClaimSummaryPage(IPage page) : base(page) { }

    public async Task<string> GetClaimNumberAsync() =>
        await GetTextAsync(ClaimNumberSelector);

    public async Task<string> GetStatusAsync() =>
        await GetTextAsync(ClaimStatusSelector);

    public async Task<string> GetAssignedToAsync() =>
        await GetTextAsync(AssignedToSelector);

    public async Task<bool> IsSubmissionSuccessfulAsync() =>
        await IsVisibleAsync(SuccessBannerSelector);

    /// <summary>
    /// Reads all available claim summary fields into a ClaimResult.
    /// </summary>
    public async Task<ClaimResult> ReadSummaryAsync()
    {
        var statusText = await GetStatusAsync();

        return new ClaimResult
        {
            ClaimNumber = await GetClaimNumberAsync(),
            PolicyNumber = await GetTextAsync(PolicyNumberSelector),
            Status = Enum.TryParse<ClaimStatus>(statusText, true, out var status) ? status : ClaimStatus.Open,
            AssignedTo = await GetAssignedToAsync(),
            CreatedDate = DateTime.Parse(await GetTextAsync(CreatedDateSelector))
        };
    }
}
