using Microsoft.Extensions.DependencyInjection;
using PlaywrightGuidewire.Infrastructure.Config;
using PlaywrightGuidewire.Services.D365;
using PlaywrightGuidewire.Services.Interfaces;

namespace PlaywrightGuidewire.Services;

public static class ServiceRegistration
{
    public static IServiceCollection AddGuidewireServices(this IServiceCollection services)
    {
        services.AddHttpClient(nameof(D365SoapService), (sp, client) =>
        {
            var settings = sp.GetRequiredService<D365Settings>();
            client.Timeout = TimeSpan.FromSeconds(30);
        });

        services.AddSingleton<ID365Service, D365SoapService>();

        return services;
    }
}
