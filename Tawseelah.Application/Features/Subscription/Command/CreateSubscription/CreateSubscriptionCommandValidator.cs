using FluentValidation;

namespace Tawseelah.Application.Features.Subscription.Command.CreateSubscription;

public sealed class CreateSubscriptionCommandValidator : AbstractValidator<CreateSubscriptionCommand>
{
    public CreateSubscriptionCommandValidator()
    {
        RuleFor(command => command.RiderId)
            .NotEmpty().WithMessage("Rider ID is required.");

        RuleFor(command => command.DiscountPercentage)
            .GreaterThan(0m)
            .LessThanOrEqualTo(100m)
            .WithMessage("Discount must be greater than zero and at most 100 percent.");

        RuleFor(command => command.ExpiryDate)
            .NotEmpty().WithMessage("Expiry date is required.");
    }
}
