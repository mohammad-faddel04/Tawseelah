using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Infrastructure.External;

internal sealed class HaversineRoutingService : IRoutingService
{
    private const double RoadFactor = 1.25;      // Straight-line * 1.25 approximates real city roads
    private const double AverageSpeedKmh = 35.0; // Realistic urban average speed

    public Task<RouteEstimate> GetRouteEstimateAsync(
        Location pickup,
        Location dropoff,
        CancellationToken cancellationToken = default)
    {
        var straightLineKm = GeoDistance.CalculateKm(pickup, dropoff);
        var estimatedDistanceKm = Math.Round(straightLineKm * RoadFactor, 2);

        var estimatedMinutes = Math.Max(
            1,
            (int)Math.Ceiling((estimatedDistanceKm / AverageSpeedKmh) * 60.0));

        
        var estimate = new RouteEstimate(estimatedDistanceKm, estimatedMinutes);

        return Task.FromResult(estimate);
    }
}