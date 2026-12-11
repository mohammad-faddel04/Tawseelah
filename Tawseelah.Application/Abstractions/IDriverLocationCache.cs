using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Application.Abstractions;
public sealed record NearbyDriver(Guid DriverId, double DistanceKm);

public interface IDriverLocationCache
{
    // Fast write: Updates the driver's current GPS location in memory
    Task UpsertLocationAsync(
        Guid driverId,
        Location location,
        DateTimeOffset timestamp,
        CancellationToken cancellationToken = default);

    // fast Read: return NearByDriver
    Task<IReadOnlyList<NearbyDriver>> GetNearbyActiveDriversAsync(
        Location pickupLocation,
        double radiusInKilometers,
        int maxResults = 10,
        CancellationToken cancellationToken = default);

    // Cleanup: Removes the driver from the map when they go offline
    Task RemoveLocationAsync(Guid driverId, CancellationToken cancellationToken = default);
}