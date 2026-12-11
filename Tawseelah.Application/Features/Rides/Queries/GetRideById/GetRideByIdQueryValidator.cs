using FluentValidation;
namespace Tawseelah.Application.Features.Rides.Queries;
public sealed class GetRideByIdQueryValidator : AbstractValidator<GetRideByIdQuery>
{
    public GetRideByIdQueryValidator()
    {
        RuleFor(x => x.RideId)
            .NotEmpty()
            .WithMessage("RideId is required to fetch the ride details.");
        
    }
}