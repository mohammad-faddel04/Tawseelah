using FluentValidation;

namespace Tawseelah.Application.Features.VehicleCategory.Command.CreateVehicleCategory;

public sealed class CreateVehicleCategoryCommandValidator : AbstractValidator<CreateVehicleCategoryCommand>
{
    public CreateVehicleCategoryCommandValidator()
    {
        RuleFor(command => command.Name)
            .NotEmpty().WithMessage("Category name is required.");

        RuleFor(command => command.BaseFare)
            .GreaterThanOrEqualTo(0m).WithMessage("Base fare cannot be negative.");

        RuleFor(command => command.PricePerKm)
            .GreaterThanOrEqualTo(0m).WithMessage("Price per kilometer cannot be negative.");

        RuleFor(command => command.PricePerMinute)
            .GreaterThanOrEqualTo(0m).WithMessage("Price per minute cannot be negative.");
    }
}
