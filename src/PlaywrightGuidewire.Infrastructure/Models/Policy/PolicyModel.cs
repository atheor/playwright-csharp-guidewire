namespace PlaywrightGuidewire.Infrastructure.Models.Policy;

public class PolicyModel
{
    public string PolicyNumber { get; set; } = string.Empty;
    public string AccountNumber { get; set; } = string.Empty;
    public PolicyType PolicyType { get; set; }
    public PolicyHolderInfo PolicyHolder { get; set; } = new();
    public DateTime EffectiveDate { get; set; } = DateTime.Today;
    public DateTime ExpirationDate { get; set; } = DateTime.Today.AddYears(1);
    public List<CoverageInfo> Coverages { get; set; } = new();
}

public class PolicyHolderInfo
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public AddressInfo Address { get; set; } = new();

    public string FullName => $"{FirstName} {LastName}".Trim();
}

public class AddressInfo
{
    public string Street { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
    public string Country { get; set; } = "US";
}

public class CoverageInfo
{
    public string CoverageCode { get; set; } = string.Empty;
    public decimal LimitAmount { get; set; }
    public decimal DeductibleAmount { get; set; }
}

public enum PolicyType
{
    PersonalAuto,
    HomeOwners,
    CommercialAuto,
    GeneralLiability,
    WorkersComp
}
