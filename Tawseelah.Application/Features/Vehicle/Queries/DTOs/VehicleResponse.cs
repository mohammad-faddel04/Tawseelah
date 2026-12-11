namespace Tawseelah.Application.Features.Vehicle.Queries.DTOs;

public sealed record VehicleResponse(
    Guid VehicleId,
    Guid VehicleCategoryId,
    string Make,
    string Model,
    string LicensePlate,
    string Color);
