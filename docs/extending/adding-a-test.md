# Adding a Test

This guide walks through adding a new test to the test suite.

---

## Step 1: Decide Where the Test Belongs

Tests are organised by functional area:

```
PlaywrightGuidewire.Tests/
├── Claims/
│   ├── NewClaimTests.cs       ← Claim submission scenarios
│   └── ClaimSearchTests.cs    ← Claim search scenarios
└── Policy/
    └── PolicyTests.cs         ← Policy lookup scenarios
```

If no matching file exists for the new functional area, create a new test class in a new folder.

---

## Step 2: Choose the Test Data Approach

| Scenario | Approach |
|---|---|
| Standard business scenario already covered by a Mother preset | Use `ClaimMother` or `PolicyMother` |
| Specific combination of values not in any preset | Use `new ClaimBuilder()...Build()` |
| Parametrised test with multiple data sets | Use `[TestCase]` with builder or mother |

---

## Step 3: Write the Test

All tests follow the same structure: extend `BaseTest`, add `[Category]` attributes, implement AAA (Arrange / Act / Assert).

### Minimal Example

```csharp
[TestFixture]
[Category("Claims"), Category("E2E")]
public class NewClaimTests : BaseTest
{
    [Test]
    public async Task Submit_Auto_Collision_Claim_Creates_Claim_And_D365_Case()
    {
        // Arrange — use a Mother for standard scenario
        var claim = ClaimMother.MinimalAutoLoss();

        // Act — workflows do all the UI work
        var workflow = _workflowFactory.Claims(Page);
        var result   = await workflow.CreateNewClaimAsync(claim);

        // Assert — verify the returned domain result
        Assert.That(result.ClaimNumber, Is.Not.Empty);
        Assert.That(result.Status, Is.EqualTo(ClaimStatus.Open));
        Assert.That(result.D365CaseId, Is.Not.Null.And.Not.Empty);
    }
}
```

### Custom Data with Builder

```csharp
[Test]
public async Task Submit_Custom_Commercial_Claim_Creates_Claim()
{
    // Arrange — use Builder when customisation is needed
    var claim = new ClaimBuilder()
        .WithPolicyNumber("CP-200001")
        .WithCoverageType(CoverageType.Commercial)
        .WithLossType(LossType.PropertyDamage)
        .WithLossDescription("Water damage to commercial property")
        .WithLossLocation("789 Commerce Blvd, Houston TX 77002")
        .WithClaimant("Acme Corp", "Claims Dept", "555-ACME", "claims@acme.com")
        .Build();

    // Act
    var workflow = _workflowFactory.Claims(Page);
    var result   = await workflow.CreateNewClaimAsync(claim);

    // Assert
    Assert.That(result.ClaimNumber, Is.Not.Empty);
    Assert.That(result.Status, Is.EqualTo(ClaimStatus.Open));
}
```

### Negative Test (Not Found)

```csharp
[Test]
public async Task Search_By_Invalid_Claim_Number_Returns_Null()
{
    // Arrange
    const string invalidClaimNumber = "CLM-NONEXISTENT-99999";

    // Act
    var workflow = _workflowFactory.Claims(Page);
    var result   = await workflow.FindClaimByNumberAsync(invalidClaimNumber);

    // Assert
    Assert.That(result, Is.Null);
}
```

### Parametrised Test

```csharp
[TestCase("PA-100001", PolicyStatus.InForce)]
[TestCase("PA-100002", PolicyStatus.Cancelled)]
public async Task Search_Policy_Returns_Expected_Status(
    string policyNumber, PolicyStatus expectedStatus)
{
    var workflow = _workflowFactory.Policy(Page);
    var result   = await workflow.FindPolicyByNumberAsync(policyNumber);

    Assert.That(result, Is.Not.Null);
    Assert.That(result!.Status, Is.EqualTo(expectedStatus));
}
```

---

## Step 4: Apply Categories

Use `[Category]` to tag tests for selective execution. Apply at least one functional area category:

```csharp
[TestFixture]
[Category("Claims")]   // functional area
[Category("E2E")]      // test scope (full end-to-end vs. partial)
public class NewClaimTests : BaseTest { ... }
```

| Category | Meaning |
|---|---|
| `Claims` | Claim-related tests |
| `Policy` | Policy-related tests |
| `E2E` | Full end-to-end (UI + D365) |

---

## Step 5: Name the Test

Use the `Subject_Condition_ExpectedResult` naming convention:

```
Submit_Auto_Collision_Claim_Creates_Claim_And_D365_Case
Search_By_Invalid_Claim_Number_Returns_Null
Search_Active_PersonalAuto_Policy_Returns_Summary
```

Avoid abbreviations. The test name should be understandable without reading the body.

---

## Checklist

- [ ] Test class extends `BaseTest`
- [ ] `[TestFixture]` and `[Category]` applied at class level
- [ ] `[Test]` applied to each test method
- [ ] Test follows Arrange / Act / Assert
- [ ] Test data uses Builder or Mother — no inline strings
- [ ] Workflow method, not `IPage`, is the entry point for all UI interaction
- [ ] Test name follows `Subject_Condition_ExpectedResult`
- [ ] Test is `async Task` (never `void` or synchronous)
