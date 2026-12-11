using FluentValidation;
namespace Tawseelah.Application.Features.Rides.Queries;
public sealed class GetRideHistoryForRiderQueryValidator : AbstractValidator<GetRideHistoryForRiderQuery>
{
    public GetRideHistoryForRiderQueryValidator()
    {
        RuleFor(x => x.RiderId)
            .NotEmpty()
            .WithMessage("RiderId is required.");
    }
}