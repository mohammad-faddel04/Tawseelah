using FluentValidation;

namespace Tawseelah.Application.Features.Payment.Queries.GetPaymentByRideId;

public sealed class GetPaymentByRideIdQueryValidator
    : AbstractValidator<GetPaymentByRideIdQuery>
{
    public GetPaymentByRideIdQueryValidator()
    {
        RuleFor(query => query.RideId)
            .NotEmpty().WithMessage("Ride ID is required.");
    }
}
