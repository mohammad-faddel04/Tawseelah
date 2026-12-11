namespace Tawseelah.Application.Features.SupportTicket.Queries.DTOs;

internal static class SupportTicketResponseMapper
{
    public static SupportTicketResponse Map(Tawseelah.Domain.Entities.SupportTicket ticket) =>
        new(
            ticket.Id,
            ticket.RideId,
            ticket.RaisedBy,
            ticket.IssueText,
            ticket.AdminResponse,
            ticket.Status,
            ticket.Priority,
            ticket.CreatedAt,
            ticket.ResolvedAt,
            ticket.ClosedAt);
}
