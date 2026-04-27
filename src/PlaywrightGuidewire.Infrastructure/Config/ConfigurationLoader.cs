using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace PlaywrightGuidewire.Infrastructure.Config;

public static class ConfigurationLoader
{
    public static TestConfig Load(string? environment = null)
    {
        var env = environment
            ?? Environment.GetEnvironmentVariable("TEST_ENVIRONMENT")
            ?? "Development";

        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .AddJsonFile($"appsettings.{env}.json", optional: true, reloadOnChange: false)
            .AddEnvironmentVariables(prefix: "GW_")
            .Build();

        var testConfig = new TestConfig();
        config.Bind(testConfig);
        return testConfig;
    }

    public static IServiceCollection AddTestConfiguration(
        this IServiceCollection services,
        string? environment = null)
    {
        var config = Load(environment);
        services.AddSingleton(config);
        services.AddSingleton(config.TestSettings);
        services.AddSingleton(config.D365Settings);
        services.AddSingleton(config.BrowserSettings);
        return services;
    }
}
