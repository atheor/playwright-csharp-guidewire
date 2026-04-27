using PlaywrightGuidewire.Infrastructure.Models.Claims;
using PlaywrightGuidewire.Infrastructure.TestData.Builders;

namespace PlaywrightGuidewire.Infrastructure.TestData.Mothers;

/// <summary>
/// Object Mother providing canonical, named claim presets for tests.
/// Use these for readability; customize via ClaimBuilder for edge cases.
/// </summary>
public static class ClaimMother
{
    public static ClaimModel MinimalAutoLoss() =>
        new ClaimBuilder()
            .WithPolicyNumber("PA-100001")
            .WithCoverageType(CoverageType.Auto)
            .WithLossType(LossType.Collision)
            .WithLossDate(DateTime.Today.AddDays(-1))
            .WithLossDescription("Minor rear-end collision in parking lot.")
            .WithLossLocation("200 W Madison St, Chicago, IL 60606")
            .WithClaimant("Alice", "Johnson", "555-0301", "alice.j@example.com")
            .WithVehicle("Toyota", "Camry", 2021, "1HGBH41JXMN109186", "ABC-1234", "IL")
            .Build();

    public static ClaimModel AutoTheft() =>
        new ClaimBuilder()
            .WithPolicyNumber("PA-100002")
            .WithCoverageType(CoverageType.Auto)
            .WithLossType(LossType.Theft)
            .WithLossDate(DateTime.Today.AddDays(-5))
            .WithLossDescription("Vehicle stolen from overnight parking garage.")
            .WithLossLocation("900 N Michigan Ave, Chicago, IL 60611")
            .WithClaimant("Bob", "Williams", "555-0302", "bob.w@example.com")
            .WithVehicle("Honda", "Accord", 2022, "2HGFE2F59NH123456", "XYZ-5678", "IL")
            .Build();

    public static ClaimModel PropertyFireLoss() =>
        new ClaimBuilder()
            .WithPolicyNumber("HO-200001")
            .WithCoverageType(CoverageType.Property)
            .WithLossType(LossType.Fire)
            .WithLossDate(DateTime.Today.AddDays(-2))
            .WithLossDescription("Kitchen fire causing smoke and structural damage.")
            .WithLossLocation("789 Elm St, Naperville, IL 60540")
            .WithClaimant("Carol", "Davis", "555-0303", "carol.d@example.com")
            .WithProperty("789 Elm St", "Naperville", "IL", "60540")
            .Build();

    public static ClaimModel PropertyWindHailLoss() =>
        new ClaimBuilder()
            .WithPolicyNumber("HO-200002")
            .WithCoverageType(CoverageType.Property)
            .WithLossType(LossType.WindHail)
            .WithLossDate(DateTime.Today.AddDays(-7))
            .WithLossDescription("Roof and siding damage from severe hailstorm.")
            .WithLossLocation("321 Maple Dr, Aurora, IL 60505")
            .WithClaimant("David", "Martinez", "555-0304", "david.m@example.com")
            .WithProperty("321 Maple Dr", "Aurora", "IL", "60505")
            .Build();

    public static ClaimModel WorkersCompLoss() =>
        new ClaimBuilder()
            .WithPolicyNumber("WC-300001")
            .WithCoverageType(CoverageType.WorkersComp)
            .WithLossType(LossType.BodyInjury)
            .WithLossDate(DateTime.Today.AddDays(-3))
            .WithLossDescription("Employee slip-and-fall in warehouse during regular work hours.")
            .WithLossLocation("500 Industrial Pkwy, Joliet, IL 60432")
            .WithClaimant("Eva", "Lee", "555-0305", "eva.l@example.com")
            .Build();
}
