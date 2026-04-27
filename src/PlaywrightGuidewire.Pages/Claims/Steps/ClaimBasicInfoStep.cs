using Microsoft.Playwright;
using PlaywrightGuidewire.Infrastructure.Models.Claims;
using PlaywrightGuidewire.Pages.Common;

namespace PlaywrightGuidewire.Pages.Claims.Steps;

/// <summary>
/// Step 1 of the New Claim wizard: basic claimant and loss type information.
/// Returns Step 2 (LossDetails) when complete.
/// </summary>
public sealed class ClaimBasicInfoStep : BaseStepPage, IClaimStep
{
    private const string ClaimantFirstNameSelector = "[data-testid='claimant-first-name'], #NewClaim_Claimant_FirstName";
    private const string ClaimantLastNameSelector = "[data-testid='claimant-last-name'], #NewClaim_Claimant_LastName";
    private const string ClaimantPhoneSelector = "[data-testid='claimant-phone'], #NewClaim_Claimant_Phone";
    private const string ClaimantEmailSelector = "[data-testid='claimant-email'], #NewClaim_Claimant_Email";
    private const string CoverageTypeSelector = "[data-testid='coverage-type'], #NewClaim_CoverageType";
    private const string LossTypeSelector = "[data-testid='loss-type'], #NewClaim_LossType";

    public ClaimBasicInfoStep(IPage page) : base(page) { }

    /// <summary>
    /// Fills basic claimant and loss info, then advances to the next step.
    /// </summary>
    public async Task<ClaimLossDetailsStep> FillAndNextAsync(ClaimModel claim)
    {
        await FillAsync(ClaimantFirstNameSelector, claim.Claimant.FirstName);
        await FillAsync(ClaimantLastNameSelector, claim.Claimant.LastName);
        await FillAsync(ClaimantPhoneSelector, claim.Claimant.Phone);
        await FillAsync(ClaimantEmailSelector, claim.Claimant.Email);
        await SelectOptionAsync(CoverageTypeSelector, claim.CoverageType.ToString());
        await SelectOptionAsync(LossTypeSelector, claim.LossType.ToString());

        await ClickNextAsync();
        return new ClaimLossDetailsStep(Page);
    }
}
