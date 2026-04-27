using PlaywrightGuidewire.Infrastructure.Models.Policy;
using PlaywrightGuidewire.Infrastructure.TestData.Builders;

namespace PlaywrightGuidewire.Infrastructure.TestData.Mothers;

/// <summary>
/// Object Mother providing canonical, named policy presets for tests.
/// </summary>
public static class PolicyMother
{
    public static PolicyModel ActivePersonalAuto() =>
        new PolicyBuilder()
            .WithPolicyNumber("PA-100001")
            .WithAccountNumber("AC-100001")
            .WithPolicyType(PolicyType.PersonalAuto)
            .WithPolicyHolder("Alice", "Johnson", "alice.j@example.com", "555-0301",
                "200 W Madison St", "Chicago", "IL", "60606")
            .WithEffectiveDate(DateTime.Today.AddMonths(-6))
            .WithExpirationDate(DateTime.Today.AddMonths(6))
            .WithCoverage("BI", 100000, 0)
            .WithCoverage("PD", 50000, 500)
            .WithCoverage("COMP", 500, 250)
            .WithCoverage("COLL", 500, 500)
            .Build();

    public static PolicyModel ActiveHomeOwners() =>
        new PolicyBuilder()
            .WithPolicyNumber("HO-200001")
            .WithAccountNumber("AC-200001")
            .WithPolicyType(PolicyType.HomeOwners)
            .WithPolicyHolder("Carol", "Davis", "carol.d@example.com", "555-0303",
                "789 Elm St", "Naperville", "IL", "60540")
            .WithEffectiveDate(DateTime.Today.AddMonths(-3))
            .WithExpirationDate(DateTime.Today.AddMonths(9))
            .WithCoverage("DwellingCov", 350000, 1000)
            .WithCoverage("PersonalProperty", 75000, 500)
            .WithCoverage("Liability", 300000, 0)
            .Build();

    public static PolicyModel ActiveWorkersComp() =>
        new PolicyBuilder()
            .WithPolicyNumber("WC-300001")
            .WithAccountNumber("AC-300001")
            .WithPolicyType(PolicyType.WorkersComp)
            .WithPolicyHolder("Acme Corp", "", "admin@acme.com", "555-0400",
                "500 Industrial Pkwy", "Joliet", "IL", "60432")
            .WithEffectiveDate(DateTime.Today.AddMonths(-1))
            .WithExpirationDate(DateTime.Today.AddMonths(11))
            .WithCoverage("WC", 1000000, 0)
            .Build();
}
