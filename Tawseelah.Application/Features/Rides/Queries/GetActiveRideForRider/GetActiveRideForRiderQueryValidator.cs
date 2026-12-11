using FluentValidation;

namespace Tawseelah.Application.Features.Rides.Queries;

public sealed class GetActiveRideForRiderQueryValidator : AbstractValidator<GetActiveRideForRiderQuery>
{
    public GetActiveRideForRiderQueryValidator()
    {
        RuleFor(x => x.RiderId)
            .NotEmpty()
            .WithMessage("RiderId is required to fetch the active ride.");
    }
}