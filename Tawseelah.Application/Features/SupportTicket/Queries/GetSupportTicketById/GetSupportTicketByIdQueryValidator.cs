using FluentValidation;

namespace Tawseelah.Application.Features.SupportTicket.Queries.GetSupportTicketById;

public sealed class GetSupportTicketByIdQueryValidator
    : AbstractValidator<GetSupportTicketByIdQuery>
{
    public GetSupportTicketByIdQueryValidator()
    {
        RuleFor(query => query.TicketId)
            .NotEmpty().WithMessage("Ticket ID is required.");
    }
}
