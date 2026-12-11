using FluentValidation;

namespace Tawseelah.Application.Features.Driver.Command.ChangeVehicle;

public sealed class ChangeVehicleCommandValidator : AbstractValidator<ChangeVehicleCommand>
{
    public ChangeVehicleCommandValidator()
    {
        RuleFor(command => command.DriverId)
            .NotEmpty().WithMessage("Driver ID is required.");

        RuleFor(command => command.NewVehicleId)
            .NotEmpty().WithMessage("Vehicle ID is required.");
    }
}
