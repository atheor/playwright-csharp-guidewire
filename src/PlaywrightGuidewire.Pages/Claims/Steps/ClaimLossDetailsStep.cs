using Microsoft.Playwright;
using PlaywrightGuidewire.Infrastructure.Models.Claims;
using PlaywrightGuidewire.Pages.Common;

namespace PlaywrightGuidewire.Pages.Claims.Steps;

/// <summary>
/// Step 2 of the New Claim wizard: loss date, location, and description.
/// Returns Step 3 (Coverages) when complete.
/// </summary>
public sealed class ClaimLossDetailsStep : BaseStepPage, IClaimStep
{
    private const string LossDateSelector = "[data-testid='loss-date'], #NewClaim_LossDate";
    private const string LossLocationSelector = "[data-testid='loss-location'], #NewClaim_LossLocation";
    private const string LossDescriptionSelector = "[data-testid='loss-description'], #NewClaim_LossDescription";

    // Vehicle-specific fields (visible when CoverageType = Auto)
    private const string VehicleMakeSelector = "[data-testid='vehicle-make'], #NewClaim_Vehicle_Make";
    private const string VehicleModelSelector = "[data-testid='vehicle-model'], #NewClaim_Vehicle_Model";
    private const string VehicleYearSelector = "[data-testid='vehicle-year'], #NewClaim_Vehicle_Year";
    private const string VehicleVinSelector = "[data-testid='vehicle-vin'], #NewClaim_Vehicle_Vin";
    private const string VehicleLicensePlateSelector = "[data-testid='vehicle-plate'], #NewClaim_Vehicle_LicensePlate";
    private const string VehicleStateSelector = "[data-testid='vehicle-state'], #NewClaim_Vehicle_State";

    // Property-specific fields (visible when CoverageType = Property)
    private const string PropertyAddressSelector = "[data-testid='property-address'], #NewClaim_Property_Address";
    private const string PropertyCitySelector = "[data-testid='property-city'], #NewClaim_Property_City";
    private const string PropertyStateSelector = "[data-testid='property-state'], #NewClaim_Property_State";
    private const string PropertyZipSelector = "[data-testid='property-zip'], #NewClaim_Property_ZipCode";

    public ClaimLossDetailsStep(IPage page) : base(page) { }

    /// <summary>
    /// Fills loss details (and vehicle/property fields if applicable), then advances.
    /// </summary>
    public async Task<ClaimCoveragesStep> FillAndNextAsync(ClaimModel claim)
    {
        await FillAsync(LossDateSelector, claim.LossDate.ToString("MM/dd/yyyy"));
        await FillAsync(LossLocationSelector, claim.LossLocation);
        await FillAsync(LossDescriptionSelector, claim.LossDescription);

        if (claim.Vehicle is not null)
            await FillVehicleInfoAsync(claim.Vehicle);

        if (claim.Property is not null)
            await FillPropertyInfoAsync(claim.Property);

        await ClickNextAsync();
        return new ClaimCoveragesStep(Page);
    }

    private async Task FillVehicleInfoAsync(VehicleInfo vehicle)
    {
        await FillAsync(VehicleMakeSelector, vehicle.Make);
        await FillAsync(VehicleModelSelector, vehicle.Model);
        await FillAsync(VehicleYearSelector, vehicle.Year.ToString());
        await FillAsync(VehicleVinSelector, vehicle.Vin);
        await FillAsync(VehicleLicensePlateSelector, vehicle.LicensePlate);
        await SelectOptionAsync(VehicleStateSelector, vehicle.State);
    }

    private async Task FillPropertyInfoAsync(PropertyInfo property)
    {
        await FillAsync(PropertyAddressSelector, property.Address);
        await FillAsync(PropertyCitySelector, property.City);
        await SelectOptionAsync(PropertyStateSelector, property.State);
        await FillAsync(PropertyZipSelector, property.ZipCode);
    }
}
