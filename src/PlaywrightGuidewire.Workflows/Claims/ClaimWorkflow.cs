using Microsoft.Extensions.Logging;
using Microsoft.Playwright;
using PlaywrightGuidewire.Infrastructure.Config;
using PlaywrightGuidewire.Infrastructure.Models.Claims;
using PlaywrightGuidewire.Infrastructure.Models.D365;
using PlaywrightGuidewire.Pages.Claims;
using PlaywrightGuidewire.Pages.Login;
using PlaywrightGuidewire.Services.Interfaces;
using PlaywrightGuidewire.Workflows.Interfaces;

namespace PlaywrightGuidewire.Workflows.Claims;

/// <summary>
/// Orchestrates claim creation across the UI (Guidewire) and API (D365).
/// No UI selectors or XML here — delegates entirely to page objects and services.
/// </summary>
public sealed class ClaimWorkflow : IClaimWorkflow
{
    private readonly IPage _page;
    private readonly ID365Service _d365Service;
    private readonly TestSettings _testSettings;
    private readonly ILogger<ClaimWorkflow> _logger;

    public ClaimWorkflow(
        IPage page,
        ID365Service d365Service,
        TestSettings testSettings,
        ILogger<ClaimWorkflow> logger)
    {
        _page = page;
        _d365Service = d365Service;
        _testSettings = testSettings;
        _logger = logger;
    }

    public async Task<ClaimResult> CreateNewClaimAsync(
        ClaimModel claim,
        string? coverageCode = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Starting new claim workflow for policy {PolicyNumber}", claim.PolicyNumber);

        // Navigate and login
        var loginPage = await LoginPage.NavigateAsync(_page, _testSettings.BaseUrl);
        var policySearchPage = await loginPage.LoginAsync(
            _testSettings.Credentials.Username,
            _testSettings.Credentials.Password);

        // Navigate the 4-step wizard using chained step pages
        var basicInfoStep = await policySearchPage.StartNewClaimForPolicyAsync(claim.PolicyNumber);
        var lossDetailsStep = await basicInfoStep.FillAndNextAsync(claim);
        var coveragesStep = await lossDetailsStep.FillAndNextAsync(claim);
        var reviewStep = await coveragesStep.SelectCoverageAndNextAsync(
            coverageCode ?? claim.CoverageType.ToString());

        var claimSummaryPage = await reviewStep.SubmitAsync();
        var claimResult = await claimSummaryPage.ReadSummaryAsync();

        _logger.LogInformation(
            "Claim {ClaimNumber} created successfully in Guidewire", claimResult.ClaimNumber);

        // Sync to D365 via SOAP
        var d365CaseId = await SyncClaimToD365Async(claim, claimResult, cancellationToken);
        claimResult.D365CaseId = d365CaseId;

        _logger.LogInformation(
            "Claim {ClaimNumber} synced to D365 case {CaseId}", claimResult.ClaimNumber, d365CaseId);

        return claimResult;
    }

    public async Task<ClaimResult?> FindClaimByNumberAsync(
        string claimNumber,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Searching for claim {ClaimNumber}", claimNumber);

        var loginPage = await LoginPage.NavigateAsync(_page, _testSettings.BaseUrl);
        await loginPage.LoginAsync(
            _testSettings.Credentials.Username,
            _testSettings.Credentials.Password);

        var claimSearchPage = new ClaimSearchPage(_page);
        await claimSearchPage.SearchByClaimNumberAsync(claimNumber);

        if (!await claimSearchPage.HasResultsAsync())
        {
            _logger.LogWarning("Claim {ClaimNumber} not found", claimNumber);
            return null;
        }

        var claimSummaryPage = await claimSearchPage.SelectClaimAsync(claimNumber);
        return await claimSummaryPage.ReadSummaryAsync();
    }

    public async Task<IReadOnlyList<ClaimResult>> FindClaimsByPolicyNumberAsync(
        string policyNumber,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Searching claims for policy {PolicyNumber}", policyNumber);

        var loginPage = await LoginPage.NavigateAsync(_page, _testSettings.BaseUrl);
        await loginPage.LoginAsync(
            _testSettings.Credentials.Username,
            _testSettings.Credentials.Password);

        var claimSearchPage = new ClaimSearchPage(_page);
        await claimSearchPage.SearchByPolicyNumberAsync(policyNumber);

        if (!await claimSearchPage.HasResultsAsync())
            return Array.Empty<ClaimResult>();

        // For each result row, open and read the summary.
        // Simplified: return count-only placeholder for list scenarios.
        // Extend by iterating result rows when a claim list page object is added.
        var count = await claimSearchPage.GetResultCountAsync();
        _logger.LogInformation("Found {Count} claim(s) for policy {PolicyNumber}", count, policyNumber);

        return Array.Empty<ClaimResult>(); // Replace with full iteration when list PO is added
    }

    private async Task<string> SyncClaimToD365Async(
        ClaimModel claim,
        ClaimResult claimResult,
        CancellationToken cancellationToken)
    {
        var d365Case = new D365CaseModel
        {
            Title = $"Guidewire Claim: {claimResult.ClaimNumber}",
            Description = $"Loss Type: {claim.LossType}. {claim.LossDescription}",
            CustomerAccountNumber = claim.PolicyNumber,
            GuidewireClaimNumber = claimResult.ClaimNumber,
            Status = D365CaseStatus.Active,
            Priority = D365CasePriority.Normal,
            CreatedOn = DateTime.UtcNow
        };

        return await _d365Service.CreateCaseAsync(d365Case, cancellationToken);
    }
}
