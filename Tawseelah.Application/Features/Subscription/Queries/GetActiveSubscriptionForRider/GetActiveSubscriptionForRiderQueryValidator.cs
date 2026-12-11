using FluentValidation;

namespace Tawseelah.Application.Features.Subscription.Queries.GetActiveSubscriptionForRider;

public sealed class GetActiveSubscriptionForRiderQueryValidator
    : AbstractValidator<GetActiveSubscriptionForRiderQuery>
{
    public GetActiveSubscriptionForRiderQueryValidator()
    {
        RuleFor(query => query.RiderId)
            .NotEmpty().WithMessage("Rider ID is required.");
    }
}
