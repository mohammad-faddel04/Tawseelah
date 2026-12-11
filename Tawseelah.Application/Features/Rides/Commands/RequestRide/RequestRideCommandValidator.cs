using FluentValidation;

namespace Tawseelah.Application.Features.Rides.Commands.RequestRide;

public sealed class RequestRideCommandValidator : AbstractValidator<RequestRideCommand>
{
    public RequestRideCommandValidator()
    {
        RuleFor(x => x.PickupLatitude)
            .InclusiveBetween(-90, 90).WithMessage("PickupLatitude must be between -90 and 90.");

        RuleFor(x => x.PickupLongitude)
            .InclusiveBetween(-180, 180).WithMessage("PickupLongitude must be between -180 and 180.");

        RuleFor(x => x.PickupAddress)
            .NotEmpty().WithMessage("PickupAddress is required.");

        RuleFor(x => x.DropoffLatitude)
            .InclusiveBetween(-90, 90).WithMessage("DropoffLatitude must be between -90 and 90.");

        RuleFor(x => x.DropoffLongitude)
            .InclusiveBetween(-180, 180).WithMessage("DropoffLongitude must be between -180 and 180.");

        RuleFor(x => x.DropoffAddress)
            .NotEmpty().WithMessage("DropoffAddress is required.");

        RuleFor(x => x.RequestedCategoryId)
            .NotEmpty().WithMessage("RequestedCategoryId is required.");
    }
}