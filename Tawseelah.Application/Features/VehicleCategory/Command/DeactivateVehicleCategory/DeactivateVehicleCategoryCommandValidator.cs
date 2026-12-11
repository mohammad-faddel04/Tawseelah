using FluentValidation;

namespace Tawseelah.Application.Features.VehicleCategory.Command.DeactivateVehicleCategory;

public sealed class DeactivateVehicleCategoryCommandValidator
    : AbstractValidator<DeactivateVehicleCategoryCommand>
{
    public DeactivateVehicleCategoryCommandValidator()
    {
        RuleFor(command => command.VehicleCategoryId)
            .NotEmpty().WithMessage("Vehicle category ID is required.");
    }
}
