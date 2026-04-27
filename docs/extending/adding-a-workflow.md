# Adding a Workflow

This guide walks through adding a new workflow to the Workflows layer. A workflow orchestrates a sequence of page interactions and/or service calls to implement a complete business operation.

---

## When to Add a Workflow

Add a new workflow class when:
- The test needs to drive a completely new functional area (e.g., Billing, Endorsements)
- A new multi-step operation is reused across more than one test

Do **not** add a workflow for single-page interactions — those can be driven directly from an existing workflow method or a helper method on the test.

---

## Step 1: Define the Interface

Create a new interface in `PlaywrightGuidewire.Workflows/Interfaces/`:

```csharp
// src/PlaywrightGuidewire.Workflows/Interfaces/IBillingWorkflow.cs

using PlaywrightGuidewire.Infrastructure.Models.Billing;

namespace PlaywrightGuidewire.Workflows.Interfaces;

public interface IBillingWorkflow
{
    /// <summary>
    /// Processes a payment for the given policy number.
    /// Returns the payment confirmation number.
    /// </summary>
    Task<PaymentResult> ProcessPaymentAsync(
        string policyNumber,
        PaymentModel payment,
        CancellationToken ct = default);

    /// <summary>
    /// Retrieves the current billing account summary for a policy.
    /// Returns null if the policy has no billing account.
    /// </summary>
    Task<BillingAccountResult?> GetBillingAccountAsync(
        string policyNumber,
        CancellationToken ct = default);
}
```

Keep interfaces focused on the domain verbs (process, retrieve, create, update). Return domain models, not `IPage` or page objects.

---

## Step 2: Implement the Workflow

Create the implementation in a new folder matching the domain area:

```csharp
// src/PlaywrightGuidewire.Workflows/Billing/BillingWorkflow.cs

using Microsoft.Extensions.Logging;
using Microsoft.Playwright;
using PlaywrightGuidewire.Infrastructure.Config;
using PlaywrightGuidewire.Infrastructure.Models.Billing;
using PlaywrightGuidewire.Pages.Billing;
using PlaywrightGuidewire.Pages.Login;
using PlaywrightGuidewire.Workflows.Interfaces;

namespace PlaywrightGuidewire.Workflows.Billing;

public class BillingWorkflow : IBillingWorkflow
{
    private readonly IPage _page;
    private readonly TestSettings _settings;
    private readonly ILogger<BillingWorkflow> _logger;

    public BillingWorkflow(IPage page, TestSettings settings, ILoggerFactory loggerFactory)
    {
        _page     = page;
        _settings = settings;
        _logger   = loggerFactory.CreateLogger<BillingWorkflow>();
    }

    public async Task<PaymentResult> ProcessPaymentAsync(
        string policyNumber, PaymentModel payment, CancellationToken ct = default)
    {
        _logger.LogInformation("Processing payment for policy {PolicyNumber}", policyNumber);

        // 1. Navigate + login
        var loginPage = await LoginPage.NavigateAsync(_page, _settings.BaseUrl);
        var homePage  = await loginPage.LoginAsync(
            _settings.Credentials.Username,
            _settings.Credentials.Password);

        // 2. Drive the billing pages
        var billingSearchPage = await homePage.GoToBillingAsync();
        var accountPage       = await billingSearchPage.FindAccountAsync(policyNumber);
        var confirmationPage  = await accountPage.ProcessPaymentAsync(payment);

        // 3. Return domain result
        return await confirmationPage.ReadResultAsync();
    }

    public async Task<BillingAccountResult?> GetBillingAccountAsync(
        string policyNumber, CancellationToken ct = default)
    {
        // ... similar pattern ...
    }
}
```

---

## Step 3: Register in WorkflowFactory

Add a factory method to `WorkflowFactory.cs` for the new workflow:

```csharp
// In WorkflowFactory.cs — add alongside existing Claims() and Policy() methods

public IBillingWorkflow Billing(IPage page) =>
    new BillingWorkflow(page, _settings, _loggerFactory);
```

No DI registration is needed for the workflow itself — `WorkflowFactory` is already registered as a singleton and it creates workflow instances on demand.

---

## Step 4: Use in Tests

```csharp
[TestFixture]
[Category("Billing"), Category("E2E")]
public class PaymentTests : BaseTest
{
    [Test]
    public async Task Process_Valid_Payment_Returns_Confirmation_Number()
    {
        // Arrange
        var payment = new PaymentBuilder()
            .WithPolicyNumber("PA-100001")
            .WithAmount(250.00m)
            .WithPaymentMethod(PaymentMethod.CreditCard)
            .Build();

        // Act
        var workflow = _workflowFactory.Billing(Page);
        var result   = await workflow.ProcessPaymentAsync("PA-100001", payment);

        // Assert
        Assert.That(result.ConfirmationNumber, Is.Not.Empty);
        Assert.That(result.Status, Is.EqualTo(PaymentStatus.Processed));
    }
}
```

---

## Checklist

- [ ] Interface is defined in `Workflows/Interfaces/`
- [ ] Interface methods return domain models, not page objects
- [ ] Implementation constructor takes `IPage`, `TestSettings`, `ILoggerFactory`
- [ ] Implementation follows: navigate → login → drive pages → return result
- [ ] Factory method added to `WorkflowFactory`
- [ ] If D365 integration is needed, `ID365Service` is also injected (see `ClaimWorkflow` as reference)
