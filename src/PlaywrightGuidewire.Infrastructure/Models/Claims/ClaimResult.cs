namespace PlaywrightGuidewire.Infrastructure.Models.Claims;

public class ClaimResult
{
    public string ClaimNumber { get; set; } = string.Empty;
    public string PolicyNumber { get; set; } = string.Empty;
    public ClaimStatus Status { get; set; }
    public string AssignedTo { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public string? D365CaseId { get; set; }
}

public enum ClaimStatus
{
    Draft,
    Open,
    InReview,
    Approved,
    Denied,
    Closed
}
