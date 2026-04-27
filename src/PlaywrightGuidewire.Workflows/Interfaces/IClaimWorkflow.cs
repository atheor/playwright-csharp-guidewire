using Microsoft.Playwright;
using PlaywrightGuidewire.Infrastructure.Models.Claims;

namespace PlaywrightGuidewire.Workflows.Interfaces;

/// <summary>
/// Defines the contract for claim-related workflow operations.
/// Tests depend on this interface, not concrete workflow classes.
/// </summary>
public interface IClaimWorkflow
{
    /// <summary>
    /// Logs in, navigates the New Claim wizard end-to-end,
    /// and returns the submitted claim result.
    /// </summary>
    Task<ClaimResult> CreateNewClaimAsync(
        ClaimModel claim,
        string? coverageCode = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Searches for a claim by claim number and returns its current state.
    /// </summary>
    Task<ClaimResult?> FindClaimByNumberAsync(
        string claimNumber,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Searches claims by policy number and returns all matching results.
    /// </summary>
    Task<IReadOnlyList<ClaimResult>> FindClaimsByPolicyNumberAsync(
        string policyNumber,
        CancellationToken cancellationToken = default);
}
