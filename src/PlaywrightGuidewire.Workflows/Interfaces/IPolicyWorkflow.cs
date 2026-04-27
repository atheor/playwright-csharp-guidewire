using Microsoft.Playwright;
using PlaywrightGuidewire.Infrastructure.Models.Policy;

namespace PlaywrightGuidewire.Workflows.Interfaces;

public interface IPolicyWorkflow
{
    /// <summary>
    /// Searches for a policy by number and returns its current state.
    /// </summary>
    Task<PolicyResult?> FindPolicyByNumberAsync(
        string policyNumber,
        CancellationToken cancellationToken = default);
}
