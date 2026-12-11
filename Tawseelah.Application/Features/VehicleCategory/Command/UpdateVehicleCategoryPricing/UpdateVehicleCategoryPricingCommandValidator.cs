using FluentValidation;

namespace Tawseelah.Application.Features.VehicleCategory.Command.UpdateVehicleCategoryPricing;

public sealed class UpdateVehicleCategoryPricingCommandValidator
    : AbstractValidator<UpdateVehicleCategoryPricingCommand>
{
    public UpdateVehicleCategoryPricingCommandValidator()
    {
        RuleFor(command => command.VehicleCategoryId)
            .NotEmpty().WithMessage("Vehicle category ID is required.");

        RuleFor(command => command.BaseFare)
            .GreaterThanOrEqualTo(0m).WithMessage("Base fare cannot be negative.");

        RuleFor(command => command.PricePerKm)
            .GreaterThanOrEqualTo(0m).WithMessage("Price per kilometer cannot be negative.");

        RuleFor(command => command.PricePerMinute)
            .GreaterThanOrEqualTo(0m).WithMessage("Price per minute cannot be negative.");
    }
}
