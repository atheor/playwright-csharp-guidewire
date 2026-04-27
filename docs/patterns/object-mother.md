# Object Mother

The Object Mother pattern provides **named, pre-configured instances** of test data objects. Each method on a mother class represents a distinct business scenario, making tests self-documenting at a glance.

---

## What Is an Object Mother?

An Object Mother is a static class containing factory methods that return fully-configured model instances. Unlike builders (which are used for customisation), mothers are used when a standard scenario is sufficient and no customisation is needed.

```csharp
// Object Mother — one line, scenario is named
var claim = ClaimMother.MinimalAutoLoss();

// Builder — multiple lines, values are explicit
var claim = new ClaimBuilder()
    .WithPolicyNumber("PA-100001")
    .WithCoverageType(CoverageType.Auto)
    .WithLossType(LossType.Collision)
    .Build();
```

---

## ClaimMother Presets

| Method | Coverage | Loss Type | Description |
|---|---|---|---|
| `MinimalAutoLoss()` | Auto | Collision | Rear-end collision; minimal vehicle info |
| `AutoTheft()` | Auto | Theft | Vehicle stolen from parking lot |
| `PropertyFireLoss()` | Property | Fire | Kitchen fire; property info included |
| `PropertyWindHailLoss()` | Property | WindHail | Storm roof damage |
| `WorkersCompLoss()` | WorkersComp | Other | Employee slip-and-fall injury |

```csharp
// All five are valid, ready-to-submit ClaimModel instances
var claim1 = ClaimMother.MinimalAutoLoss();
var claim2 = ClaimMother.AutoTheft();
var claim3 = ClaimMother.PropertyFireLoss();
var claim4 = ClaimMother.PropertyWindHailLoss();
var claim5 = ClaimMother.WorkersCompLoss();
```

---

## PolicyMother Presets

| Method | Type | Status | Notes |
|---|---|---|---|
| `ActivePersonalAuto()` | PersonalAuto | InForce | Active personal auto policy |
| `ActiveHomeOwners()` | Property | InForce | Active homeowners policy |
| `ActiveWorkersComp()` | WorkersComp | InForce | Active workers comp policy |

---

## Implementation: Mothers Use Builders

Mothers are not separate implementations — they are named `ClaimBuilder` presets:

```csharp
public static class ClaimMother
{
    public static ClaimModel MinimalAutoLoss() =>
        new ClaimBuilder()
            .WithPolicyNumber("PA-100001")
            .WithCoverageType(CoverageType.Auto)
            .WithLossType(LossType.Collision)
            .WithLossDate(DateTime.Now.AddDays(-3))
            .WithLossDescription("Rear-end collision at intersection of Main and 5th")
            .WithLossLocation("500 Main St, Houston TX 77001")
            .WithClaimant("John", "Doe", "555-100-2000", "john.doe@example.com")
            .WithVehicle("Toyota", "Camry", 2021, "1HGBH41JXMN109186", "TX ABC-123")
            .Build();
}
```

This ensures:
- Mothers always produce valid objects (builder validates defaults)
- Changing a default value propagates automatically
- Mothers and builders share the same interface

---

## Customising a Mother's Output

If a preset is almost right but one field needs to differ for a specific test, start from the mother's builder equivalent rather than from the mother itself:

```csharp
// Cannot customise further — Build() already called
var claim = ClaimMother.MinimalAutoLoss();

// Customise before Build()
var claim = new ClaimBuilder()
    .WithPolicyNumber("PA-200002")       // ← override the policy number
    .WithCoverageType(CoverageType.Auto)
    .WithLossType(LossType.Collision)
    // ... all other MinimalAutoLoss defaults ...
    .Build();
```

Or, if customisation is a common need, add a parameter to the mother:

```csharp
public static ClaimModel MinimalAutoLoss(string policyNumber = "PA-100001") =>
    new ClaimBuilder()
        .WithPolicyNumber(policyNumber)
        // ...
        .Build();
```

---

## When to Use Mother vs. Builder

| Situation | Recommendation |
|---|---|
| Test needs a standard scenario, no customisation | **Mother** |
| Test needs a specific data combination | **Builder** |
| Multiple tests share the same scenario | **Mother** |
| Parametrised test with varying values | **Builder** |
| Documenting a named business scenario | **Mother** |
| Exploratory or edge-case scenarios | **Builder** |

See [Builder Pattern](builder-pattern.md) for builder details.

---

## Adding a New Mother Preset

1. Identify a reusable business scenario not already covered
2. Add a static method to `ClaimMother` or `PolicyMother`
3. Implement using `new ClaimBuilder()...Build()`
4. Name the method after the business scenario, not technical details

```csharp
// Good naming — describes the business scenario
public static ClaimModel CommercialLiabilitySlipAndFall() => ...
public static ClaimModel AutoCollisionTotaLoss() => ...

// Bad naming — describes technical details
public static ClaimModel ClaimWithLossTypeOtherAndCoverageAuto() => ...
```
