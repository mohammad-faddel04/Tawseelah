using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Vehicle.Queries.DTOs;

namespace Tawseelah.Application.Features.Vehicle.Queries.GetVehicleById;

public sealed record GetVehicleByIdQuery(Guid VehicleId) : IQuery<VehicleResponse>;
