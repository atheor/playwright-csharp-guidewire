using PlaywrightGuidewire.Infrastructure.Models.Claims;

namespace PlaywrightGuidewire.Infrastructure.TestData.Builders;

public sealed class ClaimBuilder
{
    private string _policyNumber = "PA-100001";
    private CoverageType _coverageType = CoverageType.Auto;
    private LossType _lossType = LossType.Collision;
    private DateTime _lossDate = DateTime.Today.AddDays(-3);
    private string _lossDescription = "Test loss description";
    private string _lossLocation = "123 Main St, Springfield, IL 62701";
    private ClaimantInfo _claimant = new()
    {
        FirstName = "John",
        LastName = "Doe",
        Phone = "555-0100",
        Email = "john.doe@example.com"
    };
    private VehicleInfo? _vehicle;
    private PropertyInfo? _property;

    public ClaimBuilder WithPolicyNumber(string policyNumber)
    {
        _policyNumber = policyNumber;
        return this;
    }

    public ClaimBuilder WithCoverageType(CoverageType coverageType)
    {
        _coverageType = coverageType;
        return this;
    }

    public ClaimBuilder WithLossType(LossType lossType)
    {
        _lossType = lossType;
        return this;
    }

    public ClaimBuilder WithLossDate(DateTime lossDate)
    {
        _lossDate = lossDate;
        return this;
    }

    public ClaimBuilder WithLossDescription(string description)
    {
        _lossDescription = description;
        return this;
    }

    public ClaimBuilder WithLossLocation(string location)
    {
        _lossLocation = location;
        return this;
    }

    public ClaimBuilder WithClaimant(string firstName, string lastName, string phone = "", string email = "")
    {
        _claimant = new ClaimantInfo
        {
            FirstName = firstName,
            LastName = lastName,
            Phone = phone,
            Email = email
        };
        return this;
    }

    public ClaimBuilder WithVehicle(string make, string model, int year, string vin = "", string licensePlate = "", string state = "IL")
    {
        _vehicle = new VehicleInfo
        {
            Make = make,
            Model = model,
            Year = year,
            Vin = vin,
            LicensePlate = licensePlate,
            State = state
        };
        return this;
    }

    public ClaimBuilder WithProperty(string address, string city, string state, string zipCode)
    {
        _property = new PropertyInfo
        {
            Address = address,
            City = city,
            State = state,
            ZipCode = zipCode
        };
        return this;
    }

    public ClaimModel Build() => new()
    {
        PolicyNumber = _policyNumber,
        CoverageType = _coverageType,
        LossType = _lossType,
        LossDate = _lossDate,
        LossDescription = _lossDescription,
        LossLocation = _lossLocation,
        Claimant = _claimant,
        Vehicle = _vehicle,
        Property = _property
    };
}
