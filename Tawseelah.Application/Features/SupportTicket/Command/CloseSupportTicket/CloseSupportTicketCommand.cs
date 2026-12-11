using Tawseelah.Application.Abstractions;

namespace Tawseelah.Application.Features.SupportTicket.Command.CloseSupportTicket;

public sealed record CloseSupportTicketCommand(Guid TicketId) : ICommand;
