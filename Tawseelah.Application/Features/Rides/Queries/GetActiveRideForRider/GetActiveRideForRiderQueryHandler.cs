using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Rides.Queries.DTOs;
using Tawseelah.Domain.Shared;
namespace Tawseelah.Application.Features.Rides.Queries;
internal sealed class GetActiveRideForRiderQueryHandler : IQueryHandler<GetActiveRideForRiderQuery, RideResponse?>
{
    private readonly IRideRepository _rideRepository;
    private readonly TimeProvider _timeProvider;

    public GetActiveRideForRiderQueryHandler(IRideRepository rideRepository, TimeProvider timeProvider)
    {
        _rideRepository = rideRepository;
        _timeProvider = timeProvider;
    }

    public async Task<Result<RideResponse?>> Handle(GetActiveRideForRiderQuery request, CancellationToken cancellationToken)
    {
        var activeRide = await _rideRepository.GetActiveRideByRiderIdAsync(request.RiderId, cancellationToken);

        if (activeRide is null)
        {
            return Result.Success<RideResponse?>(null);
        }

        double? duration = null;
        if (activeRide.StartedAt.HasValue)
        {
            duration = (_timeProvider.GetUtcNow() - activeRide.StartedAt.Value).TotalMinutes;
        }

        var response = new RideResponse(
            activeRide.Id,
            activeRide.Status,
            activeRide.PickupLocation,
            activeRide.DropoffLocation,
            activeRide.Fare.Amount,
            activeRide.Fare.CurrencyCode,
            activeRide.CreatedAt,
            activeRide.StartedAt,
            activeRide.CompletedAt,
            duration
        );

        return Result.Success<RideResponse?>(response);
    }
}