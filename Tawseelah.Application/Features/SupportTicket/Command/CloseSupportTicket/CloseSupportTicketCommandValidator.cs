using FluentValidation;

namespace Tawseelah.Application.Features.SupportTicket.Command.CloseSupportTicket;

public sealed class CloseSupportTicketCommandValidator : AbstractValidator<CloseSupportTicketCommand>
{
    public CloseSupportTicketCommandValidator()
    {
        RuleFor(command => command.TicketId)
            .NotEmpty().WithMessage("Ticket ID is required.");
    }
}
