using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.VehicleCategory.Queries.DTOs;

namespace Tawseelah.Application.Features.VehicleCategory.Queries.GetVehicleCategoryById;

public sealed record GetVehicleCategoryByIdQuery(Guid VehicleCategoryId)
    : IQuery<VehicleCategoryResponse>;
