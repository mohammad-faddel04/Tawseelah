using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Enums;

namespace Tawseelah.Application.Features.SupportTicket.Command.EscalateSupportTicket;

public sealed record EscalateSupportTicketCommand(Guid TicketId, TicketPriority NewPriority) : ICommand;
