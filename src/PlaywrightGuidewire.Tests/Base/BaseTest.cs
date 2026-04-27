using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using PlaywrightGuidewire.Infrastructure.Config;
using PlaywrightGuidewire.Tests.Fixtures;
using PlaywrightGuidewire.Workflows;

namespace PlaywrightGuidewire.Tests.Base;

/// <summary>
/// Base test class for all UI tests. Extends Playwright's PageTest to get
/// a fresh IPage per test, and resolves framework services from AppFixture's DI container.
/// </summary>
[TestFixture]
public abstract class BaseTest : PageTest
{
    protected WorkflowFactory Workflows { get; private set; } = null!;
    protected BrowserSettings BrowserSettings { get; private set; } = null!;

    [SetUp]
    public void InitializeWorkflows()
    {
        Workflows = AppFixture.Services.GetRequiredService<WorkflowFactory>();
        BrowserSettings = AppFixture.Services.GetRequiredService<BrowserSettings>();
    }

    /// <summary>
    /// Configures Playwright browser launch options from BrowserSettings.
    /// </summary>
    public override BrowserNewContextOptions ContextOptions()
    {
        return new BrowserNewContextOptions
        {
            ViewportSize = new ViewportSize
            {
                Width = BrowserSettings.Viewport.Width,
                Height = BrowserSettings.Viewport.Height
            },
            IgnoreHTTPSErrors = true
        };
    }
}
