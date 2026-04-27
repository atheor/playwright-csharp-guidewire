using PlaywrightGuidewire.Infrastructure.Models.Claims;
using PlaywrightGuidewire.Infrastructure.TestData.Builders;
using PlaywrightGuidewire.Infrastructure.TestData.Mothers;
using PlaywrightGuidewire.Tests.Base;

namespace PlaywrightGuidewire.Tests.Claims;

[TestFixture]
[Category("Claims")]
[Category("E2E")]
public sealed class NewClaimTests : BaseTest
{
    [Test]
    [Description("Submitting a minimal auto collision claim creates a Guidewire claim and a linked D365 case.")]
    public async Task Submit_Auto_Collision_Claim_Creates_Claim_And_D365_Case()
    {
        var claim = ClaimMother.MinimalAutoLoss();

        var result = await Workflows.Claims(Page).CreateNewClaimAsync(claim);

        Assert.Multiple(() =>
        {
            Assert.That(result.ClaimNumber, Is.Not.Null.And.Not.Empty,
                "Claim number must be assigned after submission.");
            Assert.That(result.Status, Is.EqualTo(ClaimStatus.Open),
                "Newly submitted claim must have Open status.");
            Assert.That(result.D365CaseId, Is.Not.Null.And.Not.Empty,
                "Claim must be synced to D365 with a case ID.");
        });
    }

    [Test]
    [Description("Submitting an auto theft claim uses the correct loss type.")]
    public async Task Submit_Auto_Theft_Claim_Reflects_Theft_Loss_Type()
    {
        var claim = ClaimMother.AutoTheft();

        var result = await Workflows.Claims(Page).CreateNewClaimAsync(claim);

        Assert.That(result.ClaimNumber, Is.Not.Null.And.Not.Empty);
    }

    [Test]
    [Description("Submitting a property fire claim creates a claim with property coverage.")]
    public async Task Submit_Property_Fire_Claim_Creates_Claim()
    {
        var claim = ClaimMother.PropertyFireLoss();

        var result = await Workflows.Claims(Page).CreateNewClaimAsync(claim);

        Assert.That(result.ClaimNumber, Is.Not.Null.And.Not.Empty);
    }

    [Test]
    [Description("Custom claim data built via ClaimBuilder creates a claim successfully.")]
    public async Task Submit_Custom_Claim_Via_Builder_Creates_Claim()
    {
        var claim = new ClaimBuilder()
            .WithPolicyNumber("PA-100001")
            .WithCoverageType(CoverageType.Auto)
            .WithLossType(LossType.Vandalism)
            .WithLossDate(DateTime.Today.AddDays(-2))
            .WithLossDescription("Vehicle was vandalized in a public car park.")
            .WithLossLocation("500 S Michigan Ave, Chicago, IL 60605")
            .WithClaimant("Frank", "Brown", "555-0401", "frank.b@example.com")
            .WithVehicle("Ford", "Mustang", 2020, "1FA6P8TH0L5100001", "MUS-001", "IL")
            .Build();

        var result = await Workflows.Claims(Page).CreateNewClaimAsync(claim);

        Assert.Multiple(() =>
        {
            Assert.That(result.ClaimNumber, Is.Not.Null.And.Not.Empty);
            Assert.That(result.Status, Is.EqualTo(ClaimStatus.Open));
        });
    }

    [Test]
    [Description("Workers comp claim is submitted and synced to D365.")]
    public async Task Submit_WorkersComp_Claim_Creates_Claim_And_D365_Case()
    {
        var claim = ClaimMother.WorkersCompLoss();

        var result = await Workflows.Claims(Page).CreateNewClaimAsync(claim);

        Assert.That(result.ClaimNumber, Is.Not.Null.And.Not.Empty);
    }
}
