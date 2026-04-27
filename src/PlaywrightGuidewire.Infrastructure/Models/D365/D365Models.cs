namespace PlaywrightGuidewire.Infrastructure.Models.D365;

public class D365CaseModel
{
    public string? CaseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string CustomerAccountNumber { get; set; } = string.Empty;
    public string GuidewireClaimNumber { get; set; } = string.Empty;
    public D365CaseStatus Status { get; set; }
    public D365CasePriority Priority { get; set; }
    public DateTime CreatedOn { get; set; }
}

public class D365AccountModel
{
    public string? AccountId { get; set; }
    public string AccountNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string GuidewirePolicyNumber { get; set; } = string.Empty;
}

public enum D365CaseStatus
{
    Active,
    Resolved,
    Cancelled
}

public enum D365CasePriority
{
    Low = 1,
    Normal = 2,
    High = 3
}
