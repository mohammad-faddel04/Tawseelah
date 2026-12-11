using FluentValidation;

namespace Tawseelah.Application.Features.Vehicle.Queries.GetVehicleById;

public sealed class GetVehicleByIdQueryValidator : AbstractValidator<GetVehicleByIdQuery>
{
    public GetVehicleByIdQueryValidator()
    {
        RuleFor(query => query.VehicleId)
            .NotEmpty().WithMessage("Vehicle ID is required.");
    }
}
