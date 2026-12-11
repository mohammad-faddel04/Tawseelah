using Tawseelah.Application.Abstractions;

namespace Tawseelah.Application.Features.SupportTicket.Command.ResolveSupportTicket;

public sealed record ResolveSupportTicketCommand(Guid TicketId, string Response) : ICommand;
