using FluentValidation;

namespace Tawseelah.Application.Features.SupportTicket.Command.CreateSupportTicket;

public sealed class CreateSupportTicketCommandValidator : AbstractValidator<CreateSupportTicketCommand>
{
    public CreateSupportTicketCommandValidator()
    {
        RuleFor(command => command.RideId)
            .NotEmpty().WithMessage("Ride ID is required.");

        RuleFor(command => command.IssueText)
            .NotEmpty().WithMessage("Issue text is required.");

        RuleFor(command => command.Priority)
            .IsInEnum().WithMessage("Ticket priority is invalid.");
    }
}
