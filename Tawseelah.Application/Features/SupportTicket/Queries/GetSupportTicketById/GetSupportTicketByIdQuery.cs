using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.SupportTicket.Queries.DTOs;

namespace Tawseelah.Application.Features.SupportTicket.Queries.GetSupportTicketById;

public sealed record GetSupportTicketByIdQuery(Guid TicketId)
    : IQuery<SupportTicketResponse>;
