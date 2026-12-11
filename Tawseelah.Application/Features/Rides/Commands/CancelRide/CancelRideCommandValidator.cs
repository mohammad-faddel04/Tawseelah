using FluentValidation;
using Tawseelah.Domain.Enums;

namespace Tawseelah.Application.Features.Rides.Commands.CancelRide;

public sealed class CancelRideCommandValidator : AbstractValidator<CancelRideCommand>
{
    public CancelRideCommandValidator()
    {
        RuleFor(command => command.RideId)
            .NotEmpty();

        RuleFor(command => command.Reason)
            .IsInEnum()
            .Must(reason => reason != CancellationReason.NoShow)
            .WithMessage("Use the rider no-show command for a no-show cancellation.");

    }
}
