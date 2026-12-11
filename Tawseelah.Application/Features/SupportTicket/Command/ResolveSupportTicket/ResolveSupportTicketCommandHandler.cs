using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Shared;

namespace Tawseelah.Application.Features.SupportTicket.Command.ResolveSupportTicket;

internal sealed class ResolveSupportTicketCommandHandler : ICommandHandler<ResolveSupportTicketCommand>
{
    private readonly ISupportTicketRepository _supportTicketRepository;
    private readonly TimeProvider _timeProvider;
    private readonly IUnitOfWork _unitOfWork;

    public ResolveSupportTicketCommandHandler(
        ISupportTicketRepository supportTicketRepository,
        TimeProvider timeProvider,
        IUnitOfWork unitOfWork)
    {
        _supportTicketRepository = supportTicketRepository;
        _timeProvider = timeProvider;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        ResolveSupportTicketCommand request,
        CancellationToken cancellationToken)
    {
        var ticket = await _supportTicketRepository.GetByIdAsync(request.TicketId, cancellationToken);
        if (ticket is null)
            return Result.Failure("Support ticket not found.", ResultErrorType.NotFound);

        var result = ticket.Resolve(request.Response, _timeProvider.GetUtcNow());
        if (result.IsFailure)
            return result;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
