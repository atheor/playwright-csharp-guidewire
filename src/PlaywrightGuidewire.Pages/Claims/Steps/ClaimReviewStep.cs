using Microsoft.Playwright;
using PlaywrightGuidewire.Pages.Claims;
using PlaywrightGuidewire.Pages.Common;

namespace PlaywrightGuidewire.Pages.Claims.Steps;

/// <summary>
/// Step 4 (final) of the New Claim wizard: review and submit.
/// Returns the ClaimSummaryPage on successful submission.
/// </summary>
public sealed class ClaimReviewStep : BaseStepPage, IClaimStep
{
    private const string ReviewClaimantNameSelector = "[data-testid='review-claimant-name'], #NewClaim_Review_ClaimantName";
    private const string ReviewLossDateSelector = "[data-testid='review-loss-date'], #NewClaim_Review_LossDate";
    private const string ReviewCoverageTypeSelector = "[data-testid='review-coverage-type'], #NewClaim_Review_CoverageType";
    private const string ReviewLossTypeSelector = "[data-testid='review-loss-type'], #NewClaim_Review_LossType";
    private const string SubmitButtonSelector = "[data-testid='submit-claim-btn'], button:has-text('Submit'), button:has-text('Finish')";

    public ClaimReviewStep(IPage page) : base(page) { }

    public async Task<string> GetReviewClaimantNameAsync() =>
        await GetTextAsync(ReviewClaimantNameSelector);

    public async Task<string> GetReviewLossDateAsync() =>
        await GetTextAsync(ReviewLossDateSelector);

    public async Task<string> GetReviewCoverageTypeAsync() =>
        await GetTextAsync(ReviewCoverageTypeSelector);

    public async Task<string> GetReviewLossTypeAsync() =>
        await GetTextAsync(ReviewLossTypeSelector);

    /// <summary>
    /// Submits the claim. Returns the resulting ClaimSummaryPage.
    /// </summary>
    public async Task<ClaimSummaryPage> SubmitAsync()
    {
        await ClickAsync(SubmitButtonSelector);
        await WaitForLoadingAsync();
        return new ClaimSummaryPage(Page);
    }
}
