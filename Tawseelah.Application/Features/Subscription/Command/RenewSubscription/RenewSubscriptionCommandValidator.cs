using FluentValidation;

namespace Tawseelah.Application.Features.Subscription.Command.RenewSubscription;

public sealed class RenewSubscriptionCommandValidator : AbstractValidator<RenewSubscriptionCommand>
{
    public RenewSubscriptionCommandValidator()
    {
        RuleFor(command => command.SubscriptionId)
            .NotEmpty().WithMessage("Subscription ID is required.");

        RuleFor(command => command.DaysToAdd)
            .GreaterThan(0).WithMessage("Must add a positive number of days.");
    }
}
