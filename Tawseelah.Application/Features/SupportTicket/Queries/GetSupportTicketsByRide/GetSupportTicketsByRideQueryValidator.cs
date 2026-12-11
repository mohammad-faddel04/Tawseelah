using FluentValidation;

namespace Tawseelah.Application.Features.SupportTicket.Queries.GetSupportTicketsByRide;

public sealed class GetSupportTicketsByRideQueryValidator
    : AbstractValidator<GetSupportTicketsByRideQuery>
{
    public GetSupportTicketsByRideQueryValidator()
    {
        RuleFor(query => query.RideId)
            .NotEmpty().WithMessage("Ride ID is required.");
    }
}
