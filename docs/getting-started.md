# Getting Started

## Prerequisites

| Requirement | Minimum Version | Notes |
|---|---|---|
| .NET SDK | 8.0 | `dotnet --version` to check |
| macOS / Windows / Linux | — | All platforms supported |
| Access to a Guidewire ClaimCenter environment | — | URL configured in `appsettings` |
| Access to a D365 Organization Service endpoint | — | SOAP endpoint + credentials |

---

## 1. Clone the Repository

```bash
git clone https://github.com/atheor/playwright-csharp-guidewire.git
cd playwright-csharp-guidewire
```

---

## 2. Restore Dependencies

```bash
dotnet restore playwright-csharp-guidewire.sln
```

---

## 3. Install Playwright Browsers

Playwright requires browser binaries to be downloaded separately after the NuGet package is installed.

```bash
# Build first so the Playwright CLI is available
dotnet build src/PlaywrightGuidewire.Tests/PlaywrightGuidewire.Tests.csproj

# Install browser binaries (Chromium by default)
pwsh src/PlaywrightGuidewire.Tests/bin/Debug/net8.0/playwright.ps1 install chromium
```

> On macOS/Linux, if `pwsh` is not available, install PowerShell first:
> ```bash
> brew install --cask powershell   # macOS
> ```
> Or run the equivalent:
> ```bash
> dotnet tool install --global Microsoft.Playwright.CLI
> playwright install chromium
> ```

---

## 4. Configure Test Settings

Copy the base config and fill in your environment values:

```bash
cp src/PlaywrightGuidewire.Tests/appsettings.json \
   src/PlaywrightGuidewire.Tests/appsettings.Development.json
```

Edit `appsettings.Development.json`:

```json
{
  "TestSettings": {
    "BaseUrl": "https://your-guidewire-instance.example.com/cc",
    "Credentials": {
      "Username": "your_test_user",
      "Password": "your_password"
    }
  },
  "D365Settings": {
    "SoapEndpoint": "https://your-d365.crm.dynamics.com/XRMServices/2011/Organization.svc",
    "Username": "your_d365_user",
    "Password": "your_d365_password",
    "OrganizationName": "your_org"
  }
}
```

> **Credentials should never be committed.** Use environment variables in CI:
> ```bash
> export GW_TestSettings__Credentials__Password="secret"
> export GW_D365Settings__Password="secret"
> ```
> See [Configuration](configuration.md) for the full list of supported variables.

---

## 5. Build the Solution

```bash
dotnet build playwright-csharp-guidewire.sln
```

Expected output: `Build succeeded. 0 Warning(s). 0 Error(s).`

---

## 6. Run All Tests

```bash
dotnet test playwright-csharp-guidewire.sln
```

### Run a Specific Category

```bash
# Claims tests only
dotnet test --filter "Category=Claims"

# E2E tests only
dotnet test --filter "Category=E2E"

# Policy tests only
dotnet test --filter "Category=Policy"
```

### Run a Specific Test

```bash
dotnet test --filter "FullyQualifiedName~NewClaimTests.Submit_Auto_Collision_Claim"
```

---

## 7. Run Tests in Headed Mode

By default, `BrowserSettings.Headless` is `false` (browser window is visible). To force headless:

```bash
export GW_BrowserSettings__Headless=true
dotnet test playwright-csharp-guidewire.sln
```

---

## 8. Run Tests Against a Different Environment

```bash
export TEST_ENVIRONMENT=Staging
dotnet test playwright-csharp-guidewire.sln
```

The framework will load `appsettings.Staging.json` if it exists, overriding values in the base `appsettings.json`. See [Configuration](configuration.md) for details.

---

## 9. View Test Results

NUnit writes results to `TestResults/` by default. To generate an HTML report:

```bash
dotnet test playwright-csharp-guidewire.sln --logger "html;logFileName=results.html"
```

The report will be at `TestResults/results.html`.

---

## Common Issues

### `playwright.ps1 install` fails — PowerShell not found
Install PowerShell Core: https://github.com/PowerShell/PowerShell/releases

### `TimeoutException` on login
- Verify `BaseUrl` in `appsettings` points to a running Guidewire instance
- Check VPN / network access
- Increase `DefaultTimeout` in config

### D365 SOAP returns 401 Unauthorized
- Verify `D365Settings.Username` and `Password` are correct
- Confirm the account has sufficient D365 API permissions

### `appsettings.json` not copied to output
The `.csproj` includes `<CopyToOutputDirectory>Always</CopyToOutputDirectory>` for both settings files. If the issue persists, run `dotnet clean && dotnet build`.
