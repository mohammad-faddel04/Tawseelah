using Tawseelah.Application.Features.Driver.Queries.DTOs;

namespace Tawseelah.Application.Abstractions;

public interface IDriverReadPort
{
    Task<IReadOnlyList<Guid>> GetEligibleDriverIdsAsync(
        IReadOnlyCollection<Guid> candidateDriverIds,
        Guid vehicleCategoryId,
        CancellationToken cancellationToken = default);

    Task<DriverDashboardResponse?> GetDashboardAsync(
        Guid driverId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PendingRideOfferResponse>> GetPendingRideOffersAsync(
        Guid driverId,
        CancellationToken cancellationToken = default);

    Task<DriverActiveRideResponse?> GetActiveRideAsync(
        Guid driverId,
        CancellationToken cancellationToken = default);
}
