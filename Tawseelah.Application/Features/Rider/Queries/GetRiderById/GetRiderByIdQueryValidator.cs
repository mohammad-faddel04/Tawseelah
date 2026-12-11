using FluentValidation;

namespace Tawseelah.Application.Features.Rider.Queries.GetRiderById;

public sealed class GetRiderByIdQueryValidator : AbstractValidator<GetRiderByIdQuery>
{
    public GetRiderByIdQueryValidator()
    {
        RuleFor(query => query.RiderId)
            .NotEmpty().WithMessage("Rider ID is required.");
    }
}
