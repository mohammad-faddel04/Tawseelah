using FluentValidation;

namespace Tawseelah.Application.Features.Rides.Commands.RateRide;

public sealed class RateRideCommandValidator : AbstractValidator<RateRideCommand>
{
    public RateRideCommandValidator()
    {
        RuleFor(command => command.RideId)
            .NotEmpty();

        RuleFor(command => command.Stars)
            .InclusiveBetween(1, 5);
    }
}
