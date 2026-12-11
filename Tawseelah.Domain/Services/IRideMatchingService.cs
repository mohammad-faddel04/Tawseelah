using Tawseelah.Domain.Entities;

namespace Tawseelah.Domain.Services;

public interface IRideMatchingService
{
    bool IsDriverEligible(Driver driver, Vehicle vehicle, VehicleCategory category, Ride ride);
}
