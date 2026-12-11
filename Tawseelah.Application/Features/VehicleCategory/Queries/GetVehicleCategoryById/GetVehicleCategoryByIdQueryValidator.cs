using FluentValidation;

namespace Tawseelah.Application.Features.VehicleCategory.Queries.GetVehicleCategoryById;

public sealed class GetVehicleCategoryByIdQueryValidator
    : AbstractValidator<GetVehicleCategoryByIdQuery>
{
    public GetVehicleCategoryByIdQueryValidator()
    {
        RuleFor(query => query.VehicleCategoryId)
            .NotEmpty().WithMessage("Vehicle category ID is required.");
    }
}
