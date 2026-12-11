using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Shared;
using SubscriptionEntity = Tawseelah.Domain.Entities.Subscription;

namespace Tawseelah.Application.Features.Subscription.Command.CreateSubscription;

internal sealed class CreateSubscriptionCommandHandler
    : ICommandHandler<CreateSubscriptionCommand, Guid>
{
    private readonly IRiderRepository _riderRepository;
    private readonly ISubscriptionRepository _subscriptionRepository;
    private readonly TimeProvider _timeProvider;
    private readonly IUnitOfWork _unitOfWork;

    public CreateSubscriptionCommandHandler(
        IRiderRepository riderRepository,
        ISubscriptionRepository subscriptionRepository,
        TimeProvider timeProvider,
        IUnitOfWork unitOfWork)
    {
        _riderRepository = riderRepository;
        _subscriptionRepository = subscriptionRepository;
        _timeProvider = timeProvider;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(
        CreateSubscriptionCommand request,
        CancellationToken cancellationToken)
    {
        var rider = await _riderRepository.GetByIdAsync(
            request.RiderId,
            cancellationToken);
        if (rider is null)
            return Result.Failure<Guid>("Rider not found.", ResultErrorType.NotFound);

        var subscriptionResult = SubscriptionEntity.Create(
            rider.Id,
            request.DiscountPercentage,
            request.ExpiryDate,
            _timeProvider.GetUtcNow());
        if (subscriptionResult.IsFailure)
            return Result.Failure<Guid>(subscriptionResult.Error);

        await _subscriptionRepository.AddAsync(subscriptionResult.Value, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(subscriptionResult.Value.Id);
    }
}
