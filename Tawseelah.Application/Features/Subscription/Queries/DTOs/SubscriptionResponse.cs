namespace Tawseelah.Application.Features.Subscription.Queries.DTOs;

public sealed record SubscriptionResponse(
    Guid SubscriptionId,
    Guid RiderId,
    decimal DiscountPercentage,
    DateTimeOffset ExpiryDate);
