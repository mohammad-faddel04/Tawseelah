using FluentValidation;

namespace Tawseelah.Application.Features.SupportTicket.Command.ResolveSupportTicket;

public sealed class ResolveSupportTicketCommandValidator : AbstractValidator<ResolveSupportTicketCommand>
{
    public ResolveSupportTicketCommandValidator()
    {
        RuleFor(command => command.TicketId)
            .NotEmpty().WithMessage("Ticket ID is required.");

        RuleFor(command => command.Response)
            .NotEmpty().WithMessage("Admin response is required.");
    }
}
