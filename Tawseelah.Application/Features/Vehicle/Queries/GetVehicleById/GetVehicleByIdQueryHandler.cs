using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Vehicle.Queries.DTOs;
using Tawseelah.Domain.Shared;

namespace Tawseelah.Application.Features.Vehicle.Queries.GetVehicleById;

internal sealed class GetVehicleByIdQueryHandler
    : IQueryHandler<GetVehicleByIdQuery, VehicleResponse>
{
    private readonly IVehicleRepository _vehicleRepository;

    public GetVehicleByIdQueryHandler(IVehicleRepository vehicleRepository)
    {
        _vehicleRepository = vehicleRepository;
    }

    public async Task<Result<VehicleResponse>> Handle(
        GetVehicleByIdQuery request,
        CancellationToken cancellationToken)
    {
        var vehicle = await _vehicleRepository.GetByIdAsync(request.VehicleId, cancellationToken);

        if (vehicle is null)
            return Result.Failure<VehicleResponse>("Vehicle not found.", ResultErrorType.NotFound);

        return Result.Success(new VehicleResponse(
            vehicle.Id,
            vehicle.VehicleCategoryId,
            vehicle.Make,
            vehicle.Model,
            vehicle.LicensePlate,
            vehicle.Color));
    }
}
