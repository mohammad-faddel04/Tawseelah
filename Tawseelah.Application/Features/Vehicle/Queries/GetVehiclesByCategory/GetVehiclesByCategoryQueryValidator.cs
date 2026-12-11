using FluentValidation;

namespace Tawseelah.Application.Features.Vehicle.Queries.GetVehiclesByCategory;

public sealed class GetVehiclesByCategoryQueryValidator
    : AbstractValidator<GetVehiclesByCategoryQuery>
{
    public GetVehiclesByCategoryQueryValidator()
    {
        RuleFor(query => query.VehicleCategoryId)
            .NotEmpty().WithMessage("Vehicle category ID is required.");
    }
}
