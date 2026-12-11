using Tawseelah.Application.Features.Rider.Queries.DTOs;

namespace Tawseelah.Application.Abstractions;

public interface IRiderReadPort
{
    Task<IReadOnlyList<VehicleCategoryOptionResponse>> GetAvailableVehicleCategoriesAsync(
        CancellationToken cancellationToken = default);

    Task<RiderWalletOverviewResponse?> GetWalletOverviewAsync(
        Guid riderId,
        CancellationToken cancellationToken = default);
}
