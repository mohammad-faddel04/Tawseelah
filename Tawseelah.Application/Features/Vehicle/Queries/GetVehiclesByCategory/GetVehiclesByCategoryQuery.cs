using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Vehicle.Queries.DTOs;

namespace Tawseelah.Application.Features.Vehicle.Queries.GetVehiclesByCategory;

public sealed record GetVehiclesByCategoryQuery(Guid VehicleCategoryId)
    : IQuery<IReadOnlyList<VehicleResponse>>;
