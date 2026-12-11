using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Shared;
using SupportTicketEntity = Tawseelah.Domain.Entities.SupportTicket;

namespace Tawseelah.Application.Features.SupportTicket.Command.CreateSupportTicket;

internal sealed class CreateSupportTicketCommandHandler
    : ICommandHandler<CreateSupportTicketCommand, Guid>
{
    private readonly ISupportTicketRepository _supportTicketRepository;
    private readonly IRideRepository _rideRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly TimeProvider _timeProvider;
    private readonly IUnitOfWork _unitOfWork;

    public CreateSupportTicketCommandHandler(
        ISupportTicketRepository supportTicketRepository,
        IRideRepository rideRepository,
        ICurrentUserService currentUserService,
        TimeProvider timeProvider,
        IUnitOfWork unitOfWork)
    {
        _supportTicketRepository = supportTicketRepository;
        _rideRepository = rideRepository;
        _currentUserService = currentUserService;
        _timeProvider = timeProvider;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(
        CreateSupportTicketCommand request,
        CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId is null)
        {
            return Result.Failure<Guid>(
                "An authenticated user is required.",
                ResultErrorType.Unauthorized);
        }

        var ride = await _rideRepository.GetByIdAsync(request.RideId, cancellationToken);
        if (ride is null)
        {
            return Result.Failure<Guid>("Ride not found.", ResultErrorType.NotFound);
        }

        if (!_currentUserService.IsInRole("Admin") &&
            ride.RiderId != userId &&
            ride.DriverId != userId)
        {
            return Result.Failure<Guid>(
                "You are not allowed to create a support ticket for this ride.",
                ResultErrorType.Forbidden);
        }

        var result = SupportTicketEntity.Create(
            request.RideId,
            userId.Value,
            request.IssueText,
            _timeProvider.GetUtcNow(),
            request.Priority);
        if (result.IsFailure)
            return Result.Failure<Guid>(result.Error);

        await _supportTicketRepository.AddAsync(result.Value, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(result.Value.Id);
    }
}
