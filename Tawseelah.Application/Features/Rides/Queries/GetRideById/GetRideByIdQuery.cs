using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Rides.Queries.DTOs;
namespace Tawseelah.Application.Features.Rides.Queries;
public sealed record GetRideByIdQuery(
    Guid RideId) : IQuery<RideResponse>;