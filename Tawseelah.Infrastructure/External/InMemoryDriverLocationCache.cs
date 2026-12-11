using System.Collections.Concurrent;
using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Infrastructure.External;

internal sealed class InMemoryDriverLocationCache : IDriverLocationCache
{
    private sealed record DriverLocationEntry(Location Location, DateTimeOffset Timestamp);

    private readonly ConcurrentDictionary<Guid, DriverLocationEntry> _locations = new();

    public Task UpsertLocationAsync(
        Guid driverId,
        Location location,
        DateTimeOffset timestamp,
        CancellationToken cancellationToken = default)
    {
        _locations.AddOrUpdate(
            driverId,
            _ => new DriverLocationEntry(location, timestamp),
            (_, existing) => timestamp >= existing.Timestamp
                ? new DriverLocationEntry(location, timestamp)
                : existing); // Ignore stale out-of-order GPS pings

        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<NearbyDriver>> GetNearbyActiveDriversAsync(
        Location pickupLocation,
        double radiusInKilometers,
        int maxResult=10,
        CancellationToken cancellationToken = default)
    {
        if(maxResult<=0)
        {
            return Task.FromResult<IReadOnlyList<NearbyDriver>>(Array.Empty<NearbyDriver>());
        }
        IReadOnlyList<NearbyDriver> nearbyDrivers = _locations
            .Select(kvp => (
                DriverId: kvp.Key,
                DistanceKm: GeoDistance.CalculateKm(pickupLocation, kvp.Value.Location)))
            .Where(item => item.DistanceKm <= radiusInKilometers)
            .OrderBy(item => item.DistanceKm) // Closest drivers first, matching Redis GEOSEARCH ASC
            .Take(maxResult)
            .Select(item => new NearbyDriver(item.DriverId, Math.Round(item.DistanceKm, 2)))
            .ToList();

        return Task.FromResult(nearbyDrivers);
    }

    public Task RemoveLocationAsync(Guid driverId, CancellationToken cancellationToken = default)
    {
        _locations.TryRemove(driverId, out _);
        return Task.CompletedTask;
    }
}