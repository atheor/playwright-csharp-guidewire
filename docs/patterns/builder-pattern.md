# Builder Pattern

The Builder pattern is used for **test data creation** in the Infrastructure layer. It provides a fluent API for constructing `ClaimModel` and `PolicyModel` instances with readable, intention-revealing syntax.

---

## Why Builders for Test Data?

### The Constructor / Object Initializer Problem

As models grow, constructors and object initializers become hard to read:

```csharp
// Hard to read — what do all these positional arguments mean?
var claim = new ClaimModel("PA-100001", CoverageType.Auto, LossType.Collision,
    DateTime.Now.AddDays(-3), "Rear-end collision", "123 Main St",
    new ClaimantInfo("John", "Doe", "555-1234", "john@example.com"),
    new VehicleInfo("Toyota", "Camry", 2021, "1HGBH41JXMN109186", "ABC-123"), null);
```

### The Builder Solution

```csharp
// Readable — each line is self-documenting
var claim = new ClaimBuilder()
    .WithPolicyNumber("PA-100001")
    .WithCoverageType(CoverageType.Auto)
    .WithLossType(LossType.Collision)
    .WithLossDate(DateTime.Now.AddDays(-3))
    .WithLossDescription("Rear-end collision at intersection")
    .WithLossLocation("123 Main St, Houston TX 77001")
    .WithClaimant("John", "Doe", "555-1234", "john@example.com")
    .WithVehicle("Toyota", "Camry", 2021, "1HGBH41JXMN109186", "ABC-123")
    .Build();
```

---

## ClaimBuilder

```csharp
public class ClaimBuilder
{
    // Default values — sensible for a minimal valid claim
    private string _policyNumber     = "PA-DEFAULT-001";
    private CoverageType _coverage   = CoverageType.Auto;
    private LossType _lossType       = LossType.Collision;
    private DateTime _lossDate       = DateTime.Now.AddDays(-1);
    private string _lossDescription  = "Default test loss";
    private string _lossLocation     = "123 Test Street, Houston TX 77001";
    private ClaimantInfo _claimant   = new("Test", "User", "555-0001", "test@example.com");
    private VehicleInfo? _vehicle    = null;
    private PropertyInfo? _property  = null;

    public ClaimBuilder WithPolicyNumber(string policyNumber)   { _policyNumber = policyNumber; return this; }
    public ClaimBuilder WithCoverageType(CoverageType coverage) { _coverage = coverage; return this; }
    public ClaimBuilder WithLossType(LossType lossType)         { _lossType = lossType; return this; }
    public ClaimBuilder WithLossDate(DateTime date)             { _lossDate = date; return this; }
    public ClaimBuilder WithLossDescription(string description) { _lossDescription = description; return this; }
    public ClaimBuilder WithLossLocation(string location)       { _lossLocation = location; return this; }
    public ClaimBuilder WithClaimant(string first, string last, string phone, string email)
        { _claimant = new(first, last, phone, email); return this; }
    public ClaimBuilder WithVehicle(string make, string model, int year, string vin, string plate)
        { _vehicle = new(make, model, year, vin, plate); return this; }
    public ClaimBuilder WithProperty(string address, string city, string state, string zip)
        { _property = new(address, city, state, zip); return this; }

    // Build() creates an immutable snapshot — further With*() calls do not mutate the returned object
    public ClaimModel Build() => new ClaimModel
    {
        PolicyNumber     = _policyNumber,
        CoverageType     = _coverage,
        LossType         = _lossType,
        LossDate         = _lossDate,
        LossDescription  = _lossDescription,
        LossLocation     = _lossLocation,
        Claimant         = _claimant,
        Vehicle          = _vehicle,
        Property         = _property
    };
}
```

---

## Immutability of Build()

`Build()` creates a new `ClaimModel` from the current builder state. The builder itself can be mutated further and `Build()` called again to produce a different model — useful for parameterised tests:

```csharp
var baseBuilder = new ClaimBuilder()
    .WithPolicyNumber("PA-100001")
    .WithCoverageType(CoverageType.Auto);

// Two distinct models, sharing the base configuration
var collisionClaim = baseBuilder.WithLossType(LossType.Collision).Build();
var theftClaim     = baseBuilder.WithLossType(LossType.Theft).Build();
```

---

## PolicyBuilder

`PolicyBuilder` follows the same pattern for `PolicyModel`:

```csharp
var policy = new PolicyBuilder()
    .WithPolicyNumber("PA-100001")
    .WithAccountNumber("ACC-001")
    .WithPolicyType(PolicyType.PersonalAuto)
    .WithPolicyHolder("Jane", "Smith", "456 Oak Ave", "Houston", "TX", "77002")
    .WithEffectiveDate(DateTime.Today.AddYears(-1))
    .WithExpirationDate(DateTime.Today.AddYears(1))
    .WithCoverage("Liability", 300_000m)
    .Build();
```

---

## When to Use Builder vs. Object Mother

| Use **Builder** when... | Use **Mother** when... |
|---|---|
| The test needs a specific combination of values | A standard scenario is reused across many tests |
| You need slight variations of a base model | A human-readable preset name conveys the scenario |
| Parametrised tests with varying data | One-liner data setup with no customisation needed |

Mothers are implemented using builders internally, so they complement rather than replace each other.

See [Object Mother](object-mother.md) for details.
