using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Rides.Queries.DTOs;
using Tawseelah.Domain.Shared;

namespace Tawseelah.Application.Features.Rides.Queries;

internal sealed class GetRideHistoryForRiderQueryHandler : IQueryHandler<GetRideHistoryForRiderQuery, IReadOnlyList<RideResponse>>
{
    private readonly IRideRepository _rideRepository;
    private readonly TimeProvider _timeProvider;

    public GetRideHistoryForRiderQueryHandler(IRideRepository rideRepository, TimeProvider timeProvider)
    {
        _rideRepository = rideRepository;
        _timeProvider = timeProvider;
    }

    public async Task<Result<IReadOnlyList<RideResponse>>> Handle(GetRideHistoryForRiderQuery request, CancellationToken cancellationToken)
    {
        // 1. Fetch the list of past rides
        var rides = await _rideRepository.GetRideHistoryByRiderIdAsync(request.RiderId, cancellationToken);

        // 2. Map Domain Entities to DTOs
        var responses = new List<RideResponse>();
        foreach (var ride in rides)
        {
            double? duration = null;
            if (ride.StartedAt.HasValue)
            {
                // If it's completed, use CompletedAt. If somehow still active, use current time.
                var endTime = ride.CompletedAt ?? _timeProvider.GetUtcNow();
                duration = (endTime - ride.StartedAt.Value).TotalMinutes;
            }

            responses.Add(new RideResponse(
                ride.Id,
                ride.Status,
                ride.PickupLocation, 
                ride.DropoffLocation,
                ride.Fare.Amount,     
                ride.Fare.CurrencyCode, 
                ride.CreatedAt,       
                ride.StartedAt,
                ride.CompletedAt,
                duration
            ));
        }

        // 3. Return wrapped in a Success Result
        return Result.Success<IReadOnlyList<RideResponse>>(responses);
    }
}