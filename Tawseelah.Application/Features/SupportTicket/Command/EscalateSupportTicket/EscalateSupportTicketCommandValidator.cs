using FluentValidation;

namespace Tawseelah.Application.Features.SupportTicket.Command.EscalateSupportTicket;

public sealed class EscalateSupportTicketCommandValidator : AbstractValidator<EscalateSupportTicketCommand>
{
    public EscalateSupportTicketCommandValidator()
    {
        RuleFor(command => command.TicketId)
            .NotEmpty().WithMessage("Ticket ID is required.");

        RuleFor(command => command.NewPriority)
            .IsInEnum().WithMessage("Ticket priority is invalid.");
    }
}
