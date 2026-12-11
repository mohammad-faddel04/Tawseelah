using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Rides.Queries.DTOs;

namespace Tawseelah.Application.Features.Rides.Queries;
public sealed record GetRideHistoryForRiderQuery(Guid RiderId) : IQuery<IReadOnlyList<RideResponse>>;