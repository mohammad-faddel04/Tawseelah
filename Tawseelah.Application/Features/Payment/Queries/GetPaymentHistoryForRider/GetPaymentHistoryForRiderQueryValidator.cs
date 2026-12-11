using FluentValidation;

namespace Tawseelah.Application.Features.Payment.Queries.GetPaymentHistoryForRider;

public sealed class GetPaymentHistoryForRiderQueryValidator
    : AbstractValidator<GetPaymentHistoryForRiderQuery>
{
    public GetPaymentHistoryForRiderQueryValidator()
    {
        RuleFor(query => query.RiderId)
            .NotEmpty().WithMessage("Rider ID is required.");
    }
}
