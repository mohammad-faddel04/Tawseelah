using FluentValidation;
namespace Tawseelah.Application.Features.Rides.Commands.DriverArrive;
public sealed class DriverArriveCommandValidator : AbstractValidator<DriverArriveCommand>
{
    public DriverArriveCommandValidator()
    {
        RuleFor(x => x.RideId).NotEmpty().WithMessage("RideId is required.");
    }
}