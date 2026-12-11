using FluentValidation;

namespace Tawseelah.Application.Features.Rider.Queries.GetRiderPaymentMethods;

public sealed class GetRiderPaymentMethodsQueryValidator
    : AbstractValidator<GetRiderPaymentMethodsQuery>
{
    public GetRiderPaymentMethodsQueryValidator()
    {
        RuleFor(query => query.RiderId)
            .NotEmpty().WithMessage("Rider ID is required.");
    }
}
