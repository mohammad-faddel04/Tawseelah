using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Application.Abstractions;

public interface IRoutingService
{
    Task<RouteEstimate> GetRouteEstimateAsync(
        Location pickup, 
        Location dropoff, 
        CancellationToken cancellationToken = default);
}