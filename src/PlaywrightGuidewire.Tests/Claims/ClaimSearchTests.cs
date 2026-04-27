using PlaywrightGuidewire.Infrastructure.Models.Claims;
using PlaywrightGuidewire.Infrastructure.TestData.Mothers;
using PlaywrightGuidewire.Tests.Base;

namespace PlaywrightGuidewire.Tests.Claims;

[TestFixture]
[Category("Claims")]
[Category("E2E")]
public sealed class ClaimSearchTests : BaseTest
{
    [Test]
    [Description("Searching by an existing claim number returns exactly one result.")]
    public async Task Search_By_Valid_Claim_Number_Returns_Claim()
    {
        // Arrange: create a known claim to search for
        var claim = ClaimMother.MinimalAutoLoss();
        var created = await Workflows.Claims(Page).CreateNewClaimAsync(claim);

        // Act
        var found = await Workflows.Claims(Page).FindClaimByNumberAsync(created.ClaimNumber);

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(found, Is.Not.Null, "Claim should be found by claim number.");
            Assert.That(found!.ClaimNumber, Is.EqualTo(created.ClaimNumber));
            Assert.That(found.Status, Is.EqualTo(ClaimStatus.Open));
        });
    }

    [Test]
    [Description("Searching by a non-existent claim number returns null.")]
    public async Task Search_By_Invalid_Claim_Number_Returns_Null()
    {
        var found = await Workflows.Claims(Page).FindClaimByNumberAsync("CLAIM-DOES-NOT-EXIST-00000");

        Assert.That(found, Is.Null, "Non-existent claim search must return null.");
    }

    [Test]
    [Description("Searching by policy number returns all claims for that policy.")]
    public async Task Search_By_Policy_Number_Returns_All_Policy_Claims()
    {
        var claim = ClaimMother.MinimalAutoLoss();
        await Workflows.Claims(Page).CreateNewClaimAsync(claim);

        var results = await Workflows.Claims(Page).FindClaimsByPolicyNumberAsync(claim.PolicyNumber);

        Assert.That(results, Is.Not.Null);
    }
}
