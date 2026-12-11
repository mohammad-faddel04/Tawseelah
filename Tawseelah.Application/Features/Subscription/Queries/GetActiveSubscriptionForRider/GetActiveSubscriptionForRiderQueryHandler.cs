using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Subscription.Queries.DTOs;
using Tawseelah.Domain.Shared;

namespace Tawseelah.Application.Features.Subscription.Queries.GetActiveSubscriptionForRider;

internal sealed class GetActiveSubscriptionForRiderQueryHandler
    : IQueryHandler<GetActiveSubscriptionForRiderQuery, SubscriptionResponse>
{
    private readonly ISubscriptionRepository _subscriptionRepository;
    private readonly TimeProvider _timeProvider;

    public GetActiveSubscriptionForRiderQueryHandler(
        ISubscriptionRepository subscriptionRepository,
        TimeProvider timeProvider)
    {
        _subscriptionRepository = subscriptionRepository;
        _timeProvider = timeProvider;
    }

    public async Task<Result<SubscriptionResponse>> Handle(
        GetActiveSubscriptionForRiderQuery request,
        CancellationToken cancellationToken)
    {
        var subscription = await _subscriptionRepository.GetActiveByRiderIdAsync(
            request.RiderId,
            _timeProvider.GetUtcNow(),
            cancellationToken);

        if (subscription is null)
            return Result.Failure<SubscriptionResponse>(
                "Active subscription not found.",
                ResultErrorType.NotFound);

        return Result.Success(new SubscriptionResponse(
            subscription.Id,
            subscription.RiderId,
            subscription.DiscountPercentage,
            subscription.ExpiryDate));
    }
}
