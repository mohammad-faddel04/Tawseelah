using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Rider.Queries.DTOs;

namespace Tawseelah.Application.Features.Rider.Queries.GetRiderPaymentMethods;

public sealed record GetRiderPaymentMethodsQuery(Guid RiderId)
    : IQuery<IReadOnlyList<RiderPaymentMethodResponse>>;
