using FluentValidation;

namespace Tawseelah.Application.Features.SupportTicket.Command.StartSupportTicketProgress;

public sealed class StartSupportTicketProgressCommandValidator : AbstractValidator<StartSupportTicketProgressCommand>
{
    public StartSupportTicketProgressCommandValidator()
    {
        RuleFor(command => command.TicketId)
            .NotEmpty().WithMessage("Ticket ID is required.");
    }
}
