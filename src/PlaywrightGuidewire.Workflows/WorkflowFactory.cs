using Microsoft.Extensions.Logging;
using Microsoft.Playwright;
using PlaywrightGuidewire.Infrastructure.Config;
using PlaywrightGuidewire.Services.Interfaces;
using PlaywrightGuidewire.Workflows.Claims;
using PlaywrightGuidewire.Workflows.Interfaces;
using PlaywrightGuidewire.Workflows.Policy;

namespace PlaywrightGuidewire.Workflows;

/// <summary>
/// Creates workflow instances bound to a specific IPage.
/// Resolved from DI once per test; IPage is injected at call time.
/// </summary>
public sealed class WorkflowFactory
{
    private readonly ID365Service _d365Service;
    private readonly TestSettings _testSettings;
    private readonly ILoggerFactory _loggerFactory;

    public WorkflowFactory(
        ID365Service d365Service,
        TestSettings testSettings,
        ILoggerFactory loggerFactory)
    {
        _d365Service = d365Service;
        _testSettings = testSettings;
        _loggerFactory = loggerFactory;
    }

    public IClaimWorkflow Claims(IPage page) => new ClaimWorkflow(
        page,
        _d365Service,
        _testSettings,
        _loggerFactory.CreateLogger<ClaimWorkflow>());

    public IPolicyWorkflow Policy(IPage page) => new PolicyWorkflow(
        page,
        _d365Service,
        _testSettings,
        _loggerFactory.CreateLogger<PolicyWorkflow>());
}
