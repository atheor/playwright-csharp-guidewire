using PlaywrightGuidewire.Infrastructure.Models.D365;

namespace PlaywrightGuidewire.Services.Interfaces;

/// <summary>
/// Abstracts all D365 SOAP interactions. Consumers depend on this
/// interface, not on concrete SOAP implementation details.
/// </summary>
public interface ID365Service
{
    /// <summary>
    /// Creates a new case in D365 linked to a Guidewire claim number.
    /// Returns the created D365 Case ID.
    /// </summary>
    Task<string> CreateCaseAsync(D365CaseModel caseModel, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a D365 case by its Guidewire claim number.
    /// Returns null if not found.
    /// </summary>
    Task<D365CaseModel?> GetCaseByClaimNumberAsync(string claimNumber, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing D365 case status.
    /// </summary>
    Task UpdateCaseStatusAsync(string caseId, D365CaseStatus status, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates or updates a D365 account linked to a Guidewire policy.
    /// Returns the account ID.
    /// </summary>
    Task<string> UpsertAccountAsync(D365AccountModel accountModel, CancellationToken cancellationToken = default);

    /// <summary>
    /// Verifies D365 connectivity. Throws if the endpoint is unreachable.
    /// </summary>
    Task PingAsync(CancellationToken cancellationToken = default);
}
