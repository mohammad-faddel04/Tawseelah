using Tawseelah.Application.Abstractions;

namespace Tawseelah.Application.Features.Rides.Commands.RequestRide;

public sealed record RequestRideCommand(
    // Pickup Details
    double PickupLatitude,
    double PickupLongitude,
    string PickupAddress,

    // 3. Dropoff Details
    double DropoffLatitude,
    double DropoffLongitude,
    string DropoffAddress,

    // 4. Preferences
    Guid RequestedCategoryId

) : ICommand<Guid>;