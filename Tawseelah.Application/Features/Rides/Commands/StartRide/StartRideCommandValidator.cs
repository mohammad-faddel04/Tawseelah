using FluentValidation;

namespace Tawseelah.Application.Features.Rides.Commands.StartRide;

public sealed class StartRideCommandValidator : AbstractValidator<StartRideCommand>
{
    public StartRideCommandValidator()
    {
        RuleFor(command => command.RideId)
            .NotEmpty();

    }
}
