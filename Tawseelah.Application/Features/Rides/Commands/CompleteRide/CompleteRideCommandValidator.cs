using FluentValidation;

namespace Tawseelah.Application.Features.Rides.Commands.CompleteRide;

public sealed class CompleteRideCommandValidator : AbstractValidator<CompleteRideCommand>
{
    public CompleteRideCommandValidator()
    {
        RuleFor(command => command.RideId)
            .NotEmpty();

    }
}
