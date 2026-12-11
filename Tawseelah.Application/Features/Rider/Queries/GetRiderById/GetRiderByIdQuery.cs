using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Rider.Queries.DTOs;

namespace Tawseelah.Application.Features.Rider.Queries.GetRiderById;

public sealed record GetRiderByIdQuery(Guid RiderId) : IQuery<RiderResponse>;
