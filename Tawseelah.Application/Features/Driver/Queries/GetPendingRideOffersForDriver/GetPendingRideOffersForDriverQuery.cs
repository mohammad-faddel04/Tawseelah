using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Driver.Queries.DTOs;

namespace Tawseelah.Application.Features.Driver.Queries.GetPendingRideOffersForDriver;

public sealed record GetPendingRideOffersForDriverQuery(Guid DriverId)
    : IQuery<IReadOnlyList<PendingRideOfferResponse>>;
