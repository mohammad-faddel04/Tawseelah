using FluentValidation;

namespace Tawseelah.Application.Features.Vehicle.Command.CreateVehicle;

public sealed class CreateVehicleCommandValidator : AbstractValidator<CreateVehicleCommand>
{
    public CreateVehicleCommandValidator()
    {
        RuleFor(command => command.VehicleCategoryId)
            .NotEmpty().WithMessage("Vehicle category ID is required.");

        RuleFor(command => command.Make)
            .NotEmpty().WithMessage("Vehicle make is required.");

        RuleFor(command => command.Model)
            .NotEmpty().WithMessage("Vehicle model is required.");

        RuleFor(command => command.LicensePlate)
            .NotEmpty().WithMessage("License plate is required.");

        RuleFor(command => command.Color)
            .NotEmpty().WithMessage("Vehicle color is required.");
    }
}
