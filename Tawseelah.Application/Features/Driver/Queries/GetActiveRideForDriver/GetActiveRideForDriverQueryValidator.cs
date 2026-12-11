using FluentValidation;

namespace Tawseelah.Application.Features.Driver.Queries.GetActiveRideForDriver;

public sealed class GetActiveRideForDriverQueryValidator
    : AbstractValidator<GetActiveRideForDriverQuery>
{
    public GetActiveRideForDriverQueryValidator()
    {
        RuleFor(query => query.DriverId)
            .NotEmpty().WithMessage("Driver ID is required.");
    }
}
