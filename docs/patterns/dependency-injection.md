# Dependency Injection

The framework uses `Microsoft.Extensions.DependencyInjection` to wire all services together. DI is configured once at assembly startup in `AppFixture` and the resulting container is shared across all tests in the run.

---

## Why DI in a Test Framework?

Test frameworks that instantiate services directly in test classes suffer from:
- **Duplication** — every test recreates the same HTTP client, config reader, logger
- **Resource leaks** — `HttpClient` instances proliferate; sockets are not reused
- **Hard coupling** — tests depend on concrete classes, not interfaces

DI solves all three by managing object creation, lifetime, and disposal centrally.

---

## Container Composition (AppFixture)

The container is built once in `AppFixture.BuildContainer()`, which runs before any test in the assembly:

```csharp
var services = new ServiceCollection();

// 1. Configuration — registers TestConfig, TestSettings, D365Settings, BrowserSettings
services.AddTestConfiguration();

// 2. Services — registers ID365Service + named HttpClient
services.AddGuidewireServices();

// 3. WorkflowFactory — singleton bridge between DI and per-test IPage
services.AddSingleton<WorkflowFactory>();

// 4. Logging — console logger at Information level
services.AddLogging(b => b
    .AddConsole()
    .SetMinimumLevel(LogLevel.Information));

AppFixture.Services = services.BuildServiceProvider();
```

The built `IServiceProvider` is stored in `AppFixture.Services` (a static property) so tests can access it.

---

## Service Registrations

| Service | Interface | Lifetime | Registered By |
|---|---|---|---|
| `TestConfig` | — | Singleton | `AddTestConfiguration()` |
| `TestSettings` | — | Singleton | `AddTestConfiguration()` |
| `D365Settings` | — | Singleton | `AddTestConfiguration()` |
| `BrowserSettings` | — | Singleton | `AddTestConfiguration()` |
| `HttpClient "D365SoapService"` | `IHttpClientFactory` | Managed | `AddGuidewireServices()` |
| `D365SoapService` | `ID365Service` | Singleton | `AddGuidewireServices()` |
| `WorkflowFactory` | — | Singleton | `AppFixture` |
| `ILoggerFactory` | — | Singleton | `AddLogging()` |

---

## The IPage Problem

`IPage` is created by Playwright for each test. It cannot be registered in DI because:
1. Its creation requires an active browser context, which Playwright creates per test
2. It has per-test (not singleton or scoped) lifetime

`WorkflowFactory` bridges this gap. It is a DI singleton that holds all DI-managed dependencies, but requires an `IPage` argument at call time:

```
DI Container (singleton)         Per-test (Playwright-managed)
──────────────────────────       ───────────────────────────────
WorkflowFactory              →   .Claims(IPage) → ClaimWorkflow
  ID365Service (injected)          IPage (passed at call time)
  TestSettings (injected)          ID365Service (from factory)
  ILoggerFactory (injected)        TestSettings (from factory)
```

```csharp
// In BaseTest.SetUp:
_workflowFactory = AppFixture.Services.GetRequiredService<WorkflowFactory>();

// In test body:
var workflow = _workflowFactory.Claims(Page);  // Page is per-test
```

This keeps the DI container free of any Playwright-specific types while still allowing workflows to use DI-managed services.

---

## Adding a New DI-Registered Service

1. Define an interface in the appropriate `Interfaces/` folder
2. Implement the interface
3. Register it in the relevant `ServiceRegistration.cs` (or directly in `AppFixture` for test-only services)

```csharp
// In ServiceRegistration.cs
public static IServiceCollection AddGuidewireServices(this IServiceCollection services)
{
    // ... existing registrations ...

    services.AddSingleton<IMyNewService, MyNewService>();
    return services;
}
```

4. Inject via constructor in any class that needs it — DI resolves dependencies automatically

---

## AddTestConfiguration Extension

`ConfigurationLoader.AddTestConfiguration()` builds the layered `IConfiguration` stack and registers all configuration sections:

```csharp
public static IServiceCollection AddTestConfiguration(
    this IServiceCollection services,
    string? environment = null)
{
    var config = ConfigurationLoader.Load(environment);
    var testConfig = config.Get<TestConfig>() ?? new TestConfig();

    services.AddSingleton(testConfig);
    services.AddSingleton(testConfig.TestSettings);
    services.AddSingleton(testConfig.D365Settings);
    services.AddSingleton(testConfig.BrowserSettings);

    return services;
}
```

Any class in the framework can declare `TestSettings` or `D365Settings` as a constructor parameter and DI will resolve it automatically.

---

## AddGuidewireServices Extension

`ServiceRegistration.AddGuidewireServices()` configures the HTTP client and D365 service:

```csharp
public static IServiceCollection AddGuidewireServices(this IServiceCollection services)
{
    services.AddHttpClient("D365SoapService", (sp, client) =>
    {
        var settings = sp.GetRequiredService<D365Settings>();
        client.BaseAddress = new Uri(settings.SoapEndpoint);
        client.Timeout = TimeSpan.FromSeconds(30);
    });

    services.AddSingleton<ID365Service, D365SoapService>();
    return services;
}
```

Using a **named HttpClient** (`"D365SoapService"`) via `IHttpClientFactory` ensures:
- Connection pooling and socket reuse across all D365 calls
- Easy per-client timeout and base address configuration
- Testability — a test can override `"D365SoapService"` with a mock handler
