using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PlaywrightGuidewire.Infrastructure.Config;
using PlaywrightGuidewire.Services;
using PlaywrightGuidewire.Workflows;

namespace PlaywrightGuidewire.Tests.Fixtures;

/// <summary>
/// One-time setup fixture for the entire test run.
/// Builds the DI container and makes it available to all tests.
/// </summary>
[SetUpFixture]
public sealed class AppFixture
{
    public static IServiceProvider Services { get; private set; } = null!;

    [OneTimeSetUp]
    public void BuildContainer()
    {
        var services = new ServiceCollection();

        services.AddTestConfiguration();
        services.AddGuidewireServices();
        services.AddSingleton<WorkflowFactory>();

        services.AddLogging(logging =>
        {
            logging.AddConsole();
            logging.SetMinimumLevel(LogLevel.Information);
        });

        Services = services.BuildServiceProvider();
    }

    [OneTimeTearDown]
    public void DisposeContainer()
    {
        if (Services is IDisposable disposable)
            disposable.Dispose();
    }
}
