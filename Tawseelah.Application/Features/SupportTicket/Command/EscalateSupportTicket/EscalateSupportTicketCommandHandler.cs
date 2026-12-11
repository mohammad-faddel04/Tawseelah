using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Shared;

namespace Tawseelah.Application.Features.SupportTicket.Command.EscalateSupportTicket;

internal sealed class EscalateSupportTicketCommandHandler : ICommandHandler<EscalateSupportTicketCommand>
{
    private readonly ISupportTicketRepository _supportTicketRepository;
    private readonly TimeProvider _timeProvider;
    private readonly IUnitOfWork _unitOfWork;

    public EscalateSupportTicketCommandHandler(
        ISupportTicketRepository supportTicketRepository,
        TimeProvider timeProvider,
        IUnitOfWork unitOfWork)
    {
        _supportTicketRepository = supportTicketRepository;
        _timeProvider = timeProvider;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        EscalateSupportTicketCommand request,
        CancellationToken cancellationToken)
    {
        var ticket = await _supportTicketRepository.GetByIdAsync(request.TicketId, cancellationToken);
        if (ticket is null)
            return Result.Failure("Support ticket not found.", ResultErrorType.NotFound);

        var result = ticket.Escalate(request.NewPriority, _timeProvider.GetUtcNow());
        if (result.IsFailure)
            return result;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
