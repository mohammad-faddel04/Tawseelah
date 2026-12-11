using FluentValidation;

namespace Tawseelah.Application.Features.VehicleCategory.Command.ActivateVehicleCategory;

public sealed class ActivateVehicleCategoryCommandValidator
    : AbstractValidator<ActivateVehicleCategoryCommand>
{
    public ActivateVehicleCategoryCommandValidator()
    {
        RuleFor(command => command.VehicleCategoryId)
            .NotEmpty().WithMessage("Vehicle category ID is required.");
    }
}
