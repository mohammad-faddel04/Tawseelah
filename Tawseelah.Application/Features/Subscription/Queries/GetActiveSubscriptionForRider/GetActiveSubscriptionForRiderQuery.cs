using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Subscription.Queries.DTOs;

namespace Tawseelah.Application.Features.Subscription.Queries.GetActiveSubscriptionForRider;

public sealed record GetActiveSubscriptionForRiderQuery(Guid RiderId)
    : IQuery<SubscriptionResponse>;
