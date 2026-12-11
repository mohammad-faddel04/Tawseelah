using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Rider.Queries.DTOs;
using Tawseelah.Domain.Shared;

namespace Tawseelah.Application.Features.Rider.Queries.GetAvailableVehicleCategories;

internal sealed class GetAvailableVehicleCategoriesQueryHandler
    : IQueryHandler<GetAvailableVehicleCategoriesQuery, IReadOnlyList<VehicleCategoryOptionResponse>>
{
    private readonly IRiderReadPort _riderReadPort;

    public GetAvailableVehicleCategoriesQueryHandler(IRiderReadPort riderReadPort)
    {
        _riderReadPort = riderReadPort;
    }

    public async Task<Result<IReadOnlyList<VehicleCategoryOptionResponse>>> Handle(
        GetAvailableVehicleCategoriesQuery request,
        CancellationToken cancellationToken)
    {
        var categories = await _riderReadPort.GetAvailableVehicleCategoriesAsync(cancellationToken);
        return Result.Success(categories);
    }
}
