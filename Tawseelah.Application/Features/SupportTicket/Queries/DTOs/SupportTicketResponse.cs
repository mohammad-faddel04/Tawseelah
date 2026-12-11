using Tawseelah.Domain.Enums;

namespace Tawseelah.Application.Features.SupportTicket.Queries.DTOs;

public sealed record SupportTicketResponse(
    Guid TicketId,
    Guid RideId,
    Guid RaisedBy,
    string IssueText,
    string? AdminResponse,
    TicketStatus Status,
    TicketPriority Priority,
    DateTimeOffset CreatedAt,
    DateTimeOffset? ResolvedAt,
    DateTimeOffset? ClosedAt);
