using Tawseelah.Application.Abstractions;

namespace Tawseelah.Application.Features.Subscription.Command.CreateSubscription;

public sealed record CreateSubscriptionCommand(
    Guid RiderId,
    decimal DiscountPercentage,
    DateTimeOffset ExpiryDate) : ICommand<Guid>;
