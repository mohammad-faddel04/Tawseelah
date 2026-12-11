using Tawseelah.Application.Abstractions;

namespace Tawseelah.Application.Features.SupportTicket.Command.StartSupportTicketProgress;

public sealed record StartSupportTicketProgressCommand(Guid TicketId) : ICommand;
