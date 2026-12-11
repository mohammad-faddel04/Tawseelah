using FluentValidation;

namespace Tawseelah.Application.Features.Driver.Queries.GetDriverById;

public sealed class GetDriverByIdQueryValidator : AbstractValidator<GetDriverByIdQuery>
{
    public GetDriverByIdQueryValidator()
    {
        RuleFor(query => query.DriverId)
            .NotEmpty().WithMessage("Driver ID is required.");
    }
}
