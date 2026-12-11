using Tawseelah.Application.Abstractions;

namespace Tawseelah.Application.Features.Subscription.Command.RenewSubscription;

public sealed record RenewSubscriptionCommand(Guid SubscriptionId, int DaysToAdd) : ICommand;
