using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Vehicle.Queries.DTOs;
using Tawseelah.Domain.Shared;

namespace Tawseelah.Application.Features.Vehicle.Queries.GetVehiclesByCategory;

internal sealed class GetVehiclesByCategoryQueryHandler
    : IQueryHandler<GetVehiclesByCategoryQuery, IReadOnlyList<VehicleResponse>>
{
    private readonly IVehicleRepository _vehicleRepository;

    public GetVehiclesByCategoryQueryHandler(IVehicleRepository vehicleRepository)
    {
        _vehicleRepository = vehicleRepository;
    }

    public async Task<Result<IReadOnlyList<VehicleResponse>>> Handle(
        GetVehiclesByCategoryQuery request,
        CancellationToken cancellationToken)
    {
        var vehicles = await _vehicleRepository.GetByCategoryIdAsync(
            request.VehicleCategoryId,
            cancellationToken);
        IReadOnlyList<VehicleResponse> response = vehicles
            .Select(vehicle => new VehicleResponse(
                vehicle.Id,
                vehicle.VehicleCategoryId,
                vehicle.Make,
                vehicle.Model,
                vehicle.LicensePlate,
                vehicle.Color))
            .ToArray();

        return Result.Success(response);
    }
}
