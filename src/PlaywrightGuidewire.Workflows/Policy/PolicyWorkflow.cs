using Microsoft.Extensions.Logging;
using Microsoft.Playwright;
using PlaywrightGuidewire.Infrastructure.Config;
using PlaywrightGuidewire.Infrastructure.Models.Policy;
using PlaywrightGuidewire.Pages.Login;
using PlaywrightGuidewire.Services.Interfaces;
using PlaywrightGuidewire.Workflows.Interfaces;

namespace PlaywrightGuidewire.Workflows.Policy;

public sealed class PolicyWorkflow : IPolicyWorkflow
{
    private readonly IPage _page;
    private readonly ID365Service _d365Service;
    private readonly TestSettings _testSettings;
    private readonly ILogger<PolicyWorkflow> _logger;

    public PolicyWorkflow(
        IPage page,
        ID365Service d365Service,
        TestSettings testSettings,
        ILogger<PolicyWorkflow> logger)
    {
        _page = page;
        _d365Service = d365Service;
        _testSettings = testSettings;
        _logger = logger;
    }

    public async Task<PolicyResult?> FindPolicyByNumberAsync(
        string policyNumber,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Searching for policy {PolicyNumber}", policyNumber);

        var loginPage = await LoginPage.NavigateAsync(_page, _testSettings.BaseUrl);
        var policySearchPage = await loginPage.LoginAsync(
            _testSettings.Credentials.Username,
            _testSettings.Credentials.Password);

        await policySearchPage.SearchForPolicyAsync(policyNumber);

        if (!await policySearchPage.HasResultsAsync())
        {
            _logger.LogWarning("Policy {PolicyNumber} not found", policyNumber);
            return null;
        }

        await policySearchPage.SelectFirstSearchResultAsync();

        var policySummaryPage = new Pages.Policy.PolicySummaryPage(_page);
        return await policySummaryPage.ReadSummaryAsync();
    }
}
