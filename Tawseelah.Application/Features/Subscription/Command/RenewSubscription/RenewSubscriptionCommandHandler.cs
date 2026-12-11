using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Shared;

namespace Tawseelah.Application.Features.Subscription.Command.RenewSubscription;

internal sealed class RenewSubscriptionCommandHandler : ICommandHandler<RenewSubscriptionCommand>
{
    private readonly ISubscriptionRepository _subscriptionRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly TimeProvider _timeProvider;
    private readonly IUnitOfWork _unitOfWork;

    public RenewSubscriptionCommandHandler(
        ISubscriptionRepository subscriptionRepository,
        ICurrentUserService currentUserService,
        TimeProvider timeProvider,
        IUnitOfWork unitOfWork)
    {
        _subscriptionRepository = subscriptionRepository;
        _currentUserService = currentUserService;
        _timeProvider = timeProvider;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        RenewSubscriptionCommand request,
        CancellationToken cancellationToken)
    {
        var subscription = await _subscriptionRepository.GetByIdAsync(
            request.SubscriptionId,
            cancellationToken);
        if (subscription is null)
            return Result.Failure("Subscription not found.", ResultErrorType.NotFound);

        if (!_currentUserService.IsInRole("Admin") &&
            subscription.RiderId != _currentUserService.UserId)
        {
            return Result.Failure(
                "You are not allowed to renew this subscription.",
                ResultErrorType.Forbidden);
        }

        var result = subscription.Renew(request.DaysToAdd, _timeProvider.GetUtcNow());
        if (result.IsFailure)
            return result;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
