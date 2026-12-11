using FluentValidation;

namespace Tawseelah.Application.Features.Rides.Commands.AcceptRide;

public sealed class AcceptRideCommandValidator : AbstractValidator<AcceptRideCommand>
{
    public AcceptRideCommandValidator()
    {
        RuleFor(x => x.RideId)
            .NotEmpty().WithMessage("RideId is required.");

        RuleFor(x => x.VehicleId)
            .NotEmpty().WithMessage("VehicleId is required.");
    }
}