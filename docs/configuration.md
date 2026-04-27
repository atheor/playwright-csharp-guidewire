# Configuration

Configuration is loaded at test startup by `ConfigurationLoader` and made available to all layers through the DI container.

---

## Loading Order

Settings are merged in this priority order (highest wins):

```
1. Environment variables prefixed with GW_
2. appsettings.{TEST_ENVIRONMENT}.json
3. appsettings.json  (baseline, always loaded)
```

The environment name is resolved from:
1. The `TEST_ENVIRONMENT` environment variable
2. Defaults to `Development` if not set

---

## File Locations

All settings files are in `src/PlaywrightGuidewire.Tests/` and are copied to the output directory on build.

```
src/PlaywrightGuidewire.Tests/
├── appsettings.json                  ← Baseline; commit placeholder values only
├── appsettings.Development.json      ← Local dev overrides; DO NOT commit credentials
├── appsettings.Staging.json          ← (create as needed)
└── appsettings.CI.json               ← (create as needed; credentials via env vars)
```

---

## Full Configuration Schema

```json
{
  "TestSettings": {
    "BaseUrl": "https://gwcc.example.com/cc",
    "ApiBaseUrl": "https://gwcc.example.com/cc/rest",
    "DefaultTimeout": 30000,
    "Credentials": {
      "Username": "test_user",
      "Password": "test_password"
    }
  },
  "D365Settings": {
    "SoapEndpoint": "https://org.crm.dynamics.com/XRMServices/2011/Organization.svc",
    "Username": "d365_user@example.com",
    "Password": "d365_password",
    "OrganizationName": "org"
  },
  "BrowserSettings": {
    "Browser": "Chromium",
    "Headless": false,
    "SlowMo": 0,
    "Viewport": {
      "Width": 1920,
      "Height": 1080
    }
  }
}
```

---

## Property Reference

### TestSettings

| Property | Type | Default | Description |
|---|---|---|---|
| `BaseUrl` | string | — | Root URL of the Guidewire application (e.g. ClaimCenter) |
| `ApiBaseUrl` | string | — | Base URL for Guidewire REST endpoints (future use) |
| `DefaultTimeout` | int (ms) | `30000` | Default wait timeout for all Playwright operations |
| `Credentials.Username` | string | — | Guidewire login username |
| `Credentials.Password` | string | — | Guidewire login password |

### D365Settings

| Property | Type | Default | Description |
|---|---|---|---|
| `SoapEndpoint` | string | — | Full URL to the D365 Organization Service WSDL endpoint |
| `Username` | string | — | D365 service account username |
| `Password` | string | — | D365 service account password |
| `OrganizationName` | string | — | D365 organization name (used for some SOAP operations) |

### BrowserSettings

| Property | Type | Default | Description |
|---|---|---|---|
| `Browser` | string | `"Chromium"` | Browser to use: `Chromium`, `Firefox`, `Webkit` |
| `Headless` | bool | `false` | Run browser without a visible window |
| `SlowMo` | int (ms) | `0` | Delay between Playwright actions (useful for debugging) |
| `Viewport.Width` | int | `1920` | Browser viewport width in pixels |
| `Viewport.Height` | int | `1080` | Browser viewport height in pixels |

---

## Environment Variables

All settings can be overridden via environment variables using the `GW_` prefix and double-underscore (`__`) as the section separator.

| Environment Variable | Overrides |
|---|---|
| `GW_TestSettings__BaseUrl` | `TestSettings.BaseUrl` |
| `GW_TestSettings__Credentials__Username` | `TestSettings.Credentials.Username` |
| `GW_TestSettings__Credentials__Password` | `TestSettings.Credentials.Password` |
| `GW_TestSettings__DefaultTimeout` | `TestSettings.DefaultTimeout` |
| `GW_D365Settings__SoapEndpoint` | `D365Settings.SoapEndpoint` |
| `GW_D365Settings__Username` | `D365Settings.Username` |
| `GW_D365Settings__Password` | `D365Settings.Password` |
| `GW_BrowserSettings__Headless` | `BrowserSettings.Headless` |
| `GW_BrowserSettings__Browser` | `BrowserSettings.Browser` |
| `GW_BrowserSettings__SlowMo` | `BrowserSettings.SlowMo` |
| `TEST_ENVIRONMENT` | Active environment profile |

---

## CI / CD Recommended Setup

Store secrets in your CI system's secret manager (GitHub Secrets, Azure Key Vault, etc.) and inject as environment variables. Example for GitHub Actions:

```yaml
env:
  TEST_ENVIRONMENT: CI
  GW_TestSettings__BaseUrl: ${{ secrets.GW_BASE_URL }}
  GW_TestSettings__Credentials__Username: ${{ secrets.GW_USERNAME }}
  GW_TestSettings__Credentials__Password: ${{ secrets.GW_PASSWORD }}
  GW_D365Settings__SoapEndpoint: ${{ secrets.D365_ENDPOINT }}
  GW_D365Settings__Username: ${{ secrets.D365_USERNAME }}
  GW_D365Settings__Password: ${{ secrets.D365_PASSWORD }}
  GW_BrowserSettings__Headless: "true"
```

With this setup, `appsettings.CI.json` contains only non-sensitive values (timeouts, viewport sizes) and all credentials come exclusively from the secrets store.

---

## Accessing Configuration in Code

Configuration is injected via DI. All registered types are available in any class resolved from the container:

```csharp
// In a workflow or service constructor:
public class MyWorkflow(TestSettings settings, D365Settings d365, ...)
{
    // settings.BaseUrl, d365.SoapEndpoint etc. are available
}
```

To access the full config object:

```csharp
var config = services.GetRequiredService<TestConfig>();
```
