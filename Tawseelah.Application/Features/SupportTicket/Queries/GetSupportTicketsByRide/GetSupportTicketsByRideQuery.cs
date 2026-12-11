using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.SupportTicket.Queries.DTOs;

namespace Tawseelah.Application.Features.SupportTicket.Queries.GetSupportTicketsByRide;

public sealed record GetSupportTicketsByRideQuery(Guid RideId)
    : IQuery<IReadOnlyList<SupportTicketResponse>>;
