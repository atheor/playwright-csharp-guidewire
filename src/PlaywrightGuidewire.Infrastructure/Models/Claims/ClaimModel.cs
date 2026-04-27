namespace PlaywrightGuidewire.Infrastructure.Models.Claims;

public class ClaimModel
{
    public string PolicyNumber { get; set; } = string.Empty;
    public CoverageType CoverageType { get; set; }
    public LossType LossType { get; set; }
    public DateTime LossDate { get; set; } = DateTime.Today;
    public string LossDescription { get; set; } = string.Empty;
    public string LossLocation { get; set; } = string.Empty;
    public ClaimantInfo Claimant { get; set; } = new();
    public VehicleInfo? Vehicle { get; set; }
    public PropertyInfo? Property { get; set; }
}

public class ClaimantInfo
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public string FullName => $"{FirstName} {LastName}".Trim();
}

public class VehicleInfo
{
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public string Vin { get; set; } = string.Empty;
    public string LicensePlate { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
}

public class PropertyInfo
{
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
}

public enum CoverageType
{
    Auto,
    Property,
    Liability,
    WorkersComp,
    Commercial
}

public enum LossType
{
    Collision,
    Theft,
    Vandalism,
    Fire,
    FloodWater,
    WindHail,
    BodyInjury,
    PropertyDamage,
    Other
}
