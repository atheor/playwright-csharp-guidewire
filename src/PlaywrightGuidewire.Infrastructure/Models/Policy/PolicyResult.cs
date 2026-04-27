namespace PlaywrightGuidewire.Infrastructure.Models.Policy;

public class PolicyResult
{
    public string PolicyNumber { get; set; } = string.Empty;
    public string AccountNumber { get; set; } = string.Empty;
    public PolicyStatus Status { get; set; }
    public DateTime EffectiveDate { get; set; }
    public DateTime ExpirationDate { get; set; }
    public decimal TotalPremium { get; set; }
}

public enum PolicyStatus
{
    Draft,
    Quoted,
    Bound,
    InForce,
    Cancelled,
    Expired
}
