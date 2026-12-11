using Tawseelah.Domain.Entities;
using Tawseelah.Domain.Enums;

namespace Tawseelah.Domain.Services;

public class RideMatchingService : IRideMatchingService
{
    public bool IsDriverEligible(Driver driver, Vehicle vehicle, VehicleCategory category, Ride ride)
    {
        if (driver is null)
            throw new ArgumentNullException(nameof(driver));

        if (vehicle is null)
            throw new ArgumentNullException(nameof(vehicle));

        if (category is null)
            throw new ArgumentNullException(nameof(category));

        if (ride is null)
            throw new ArgumentNullException(nameof(ride));

        if (!driver.IsActive)
            return false;

        if (driver.Status != DriverStatus.Online)
            return false;

        if (!category.IsActive ||
            driver.VehicleId != vehicle.Id ||
            vehicle.VehicleCategoryId != category.Id ||
            category.Id != ride.RequestedCategoryId)
            return false;

        if (ride.Status != RideStatus.Requested)
            return false;

        return true;
    }
}
