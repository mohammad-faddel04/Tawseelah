using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Rides.Queries.DTOs;
namespace Tawseelah.Application.Features.Rides.Queries;
public sealed record GetActiveRideForRiderQuery(Guid RiderId) : IQuery<RideResponse?>;