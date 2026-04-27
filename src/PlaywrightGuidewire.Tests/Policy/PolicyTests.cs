using PlaywrightGuidewire.Infrastructure.Models.Policy;
using PlaywrightGuidewire.Infrastructure.TestData.Mothers;
using PlaywrightGuidewire.Tests.Base;

namespace PlaywrightGuidewire.Tests.Policy;

[TestFixture]
[Category("Policy")]
[Category("E2E")]
public sealed class PolicyTests : BaseTest
{
    [Test]
    [Description("Searching for an active personal auto policy returns the policy summary.")]
    public async Task Search_Active_PersonalAuto_Policy_Returns_Summary()
    {
        var policy = PolicyMother.ActivePersonalAuto();

        var result = await Workflows.Policy(Page).FindPolicyByNumberAsync(policy.PolicyNumber);

        Assert.Multiple(() =>
        {
            Assert.That(result, Is.Not.Null, "Policy should be found.");
            Assert.That(result!.PolicyNumber, Is.EqualTo(policy.PolicyNumber));
            Assert.That(result.Status, Is.EqualTo(PolicyStatus.InForce).Or.EqualTo(PolicyStatus.Bound),
                "Active policy must be InForce or Bound.");
        });
    }

    [Test]
    [Description("Searching for a non-existent policy returns null.")]
    public async Task Search_NonExistent_Policy_Returns_Null()
    {
        var result = await Workflows.Policy(Page).FindPolicyByNumberAsync("PA-DOES-NOT-EXIST-00000");

        Assert.That(result, Is.Null, "Non-existent policy search must return null.");
    }

    [Test]
    [Description("Active homeowners policy can be located and verified as in-force.")]
    public async Task Search_Active_HomeOwners_Policy_Returns_InForce_Status()
    {
        var policy = PolicyMother.ActiveHomeOwners();

        var result = await Workflows.Policy(Page).FindPolicyByNumberAsync(policy.PolicyNumber);

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Status, Is.EqualTo(PolicyStatus.InForce).Or.EqualTo(PolicyStatus.Bound));
    }
}
