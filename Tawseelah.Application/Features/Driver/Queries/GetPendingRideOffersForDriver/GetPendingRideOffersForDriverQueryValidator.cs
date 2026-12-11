using FluentValidation;

namespace Tawseelah.Application.Features.Driver.Queries.GetPendingRideOffersForDriver;

public sealed class GetPendingRideOffersForDriverQueryValidator
    : AbstractValidator<GetPendingRideOffersForDriverQuery>
{
    public GetPendingRideOffersForDriverQueryValidator()
    {
        RuleFor(query => query.DriverId)
            .NotEmpty().WithMessage("Driver ID is required.");
    }
}
