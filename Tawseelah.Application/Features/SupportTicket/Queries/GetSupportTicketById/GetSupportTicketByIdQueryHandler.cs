using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.SupportTicket.Queries.DTOs;
using Tawseelah.Domain.Shared;

namespace Tawseelah.Application.Features.SupportTicket.Queries.GetSupportTicketById;

internal sealed class GetSupportTicketByIdQueryHandler
    : IQueryHandler<GetSupportTicketByIdQuery, SupportTicketResponse>
{
    private readonly ISupportTicketRepository _supportTicketRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetSupportTicketByIdQueryHandler(
        ISupportTicketRepository supportTicketRepository,
        ICurrentUserService currentUserService)
    {
        _supportTicketRepository = supportTicketRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<SupportTicketResponse>> Handle(
        GetSupportTicketByIdQuery request,
        CancellationToken cancellationToken)
    {
        var ticket = await _supportTicketRepository.GetByIdAsync(request.TicketId, cancellationToken);

        if (ticket is null)
            return Result.Failure<SupportTicketResponse>(
                "Support ticket not found.",
                ResultErrorType.NotFound);

        if (!_currentUserService.IsInRole("Admin") &&
            ticket.RaisedBy != _currentUserService.UserId)
        {
            return Result.Failure<SupportTicketResponse>(
                "You are not allowed to access this support ticket.",
                ResultErrorType.Forbidden);
        }

        return Result.Success(SupportTicketResponseMapper.Map(ticket));
    }
}
