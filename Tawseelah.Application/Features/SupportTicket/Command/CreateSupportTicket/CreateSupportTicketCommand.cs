using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Enums;

namespace Tawseelah.Application.Features.SupportTicket.Command.CreateSupportTicket;

public sealed record CreateSupportTicketCommand(
    Guid RideId,
    string IssueText,
    TicketPriority Priority = TicketPriority.Medium) : ICommand<Guid>;
