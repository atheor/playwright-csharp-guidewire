using PlaywrightGuidewire.Infrastructure.Models.Policy;

namespace PlaywrightGuidewire.Infrastructure.TestData.Builders;

public sealed class PolicyBuilder
{
    private string _policyNumber = string.Empty;
    private string _accountNumber = "AC-100001";
    private PolicyType _policyType = PolicyType.PersonalAuto;
    private PolicyHolderInfo _policyHolder = new()
    {
        FirstName = "Jane",
        LastName = "Smith",
        Email = "jane.smith@example.com",
        Phone = "555-0200",
        Address = new AddressInfo
        {
            Street = "456 Oak Ave",
            City = "Chicago",
            State = "IL",
            ZipCode = "60601"
        }
    };
    private DateTime _effectiveDate = DateTime.Today;
    private DateTime _expirationDate = DateTime.Today.AddYears(1);
    private readonly List<CoverageInfo> _coverages = new();

    public PolicyBuilder WithPolicyNumber(string policyNumber)
    {
        _policyNumber = policyNumber;
        return this;
    }

    public PolicyBuilder WithAccountNumber(string accountNumber)
    {
        _accountNumber = accountNumber;
        return this;
    }

    public PolicyBuilder WithPolicyType(PolicyType policyType)
    {
        _policyType = policyType;
        return this;
    }

    public PolicyBuilder WithPolicyHolder(
        string firstName,
        string lastName,
        string email,
        string phone,
        string street,
        string city,
        string state,
        string zipCode)
    {
        _policyHolder = new PolicyHolderInfo
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            Phone = phone,
            Address = new AddressInfo
            {
                Street = street,
                City = city,
                State = state,
                ZipCode = zipCode
            }
        };
        return this;
    }

    public PolicyBuilder WithEffectiveDate(DateTime effectiveDate)
    {
        _effectiveDate = effectiveDate;
        return this;
    }

    public PolicyBuilder WithExpirationDate(DateTime expirationDate)
    {
        _expirationDate = expirationDate;
        return this;
    }

    public PolicyBuilder WithCoverage(string coverageCode, decimal limit, decimal deductible)
    {
        _coverages.Add(new CoverageInfo
        {
            CoverageCode = coverageCode,
            LimitAmount = limit,
            DeductibleAmount = deductible
        });
        return this;
    }

    public PolicyModel Build() => new()
    {
        PolicyNumber = _policyNumber,
        AccountNumber = _accountNumber,
        PolicyType = _policyType,
        PolicyHolder = _policyHolder,
        EffectiveDate = _effectiveDate,
        ExpirationDate = _expirationDate,
        Coverages = new List<CoverageInfo>(_coverages)
    };
}
