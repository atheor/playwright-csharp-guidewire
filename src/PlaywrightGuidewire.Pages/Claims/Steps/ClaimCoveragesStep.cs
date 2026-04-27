using Microsoft.Playwright;
using PlaywrightGuidewire.Pages.Common;

namespace PlaywrightGuidewire.Pages.Claims.Steps;

/// <summary>
/// Step 3 of the New Claim wizard: coverage selection and deductible acknowledgement.
/// Returns Step 4 (Review) when complete.
/// </summary>
public sealed class ClaimCoveragesStep : BaseStepPage, IClaimStep
{
    private const string PrimaryCoverageSelector = "[data-testid='primary-coverage'], #NewClaim_PrimaryCoverage";
    private const string DeductibleAcknowledgeSelector = "[data-testid='deductible-acknowledge'], #NewClaim_DeductibleAck";
    private const string CoverageNoteSelector = "[data-testid='coverage-note'], #NewClaim_CoverageNote";

    public ClaimCoveragesStep(IPage page) : base(page) { }

    /// <summary>
    /// Selects the primary coverage, optionally adds a coverage note, and advances.
    /// </summary>
    public async Task<ClaimReviewStep> SelectCoverageAndNextAsync(
        string primaryCoverageCode,
        bool acknowledgeDeductible = true,
        string? coverageNote = null)
    {
        await SelectOptionAsync(PrimaryCoverageSelector, primaryCoverageCode);

        if (acknowledgeDeductible)
        {
            var checkbox = Page.Locator(DeductibleAcknowledgeSelector);
            if (!await checkbox.IsCheckedAsync())
                await checkbox.CheckAsync();
        }

        if (!string.IsNullOrWhiteSpace(coverageNote))
            await FillAsync(CoverageNoteSelector, coverageNote);

        await ClickNextAsync();
        return new ClaimReviewStep(Page);
    }

    public async Task<IReadOnlyList<string>> GetAvailableCoveragesAsync()
    {
        var options = await Page.Locator($"{PrimaryCoverageSelector} option").AllInnerTextsAsync();
        return options;
    }
}
