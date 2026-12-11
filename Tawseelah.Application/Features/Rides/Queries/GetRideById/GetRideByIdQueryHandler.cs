using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Rides.Queries.DTOs;
using Tawseelah.Domain.Shared;
namespace Tawseelah.Application.Features.Rides.Queries;
internal sealed class GetRideByIdQueryHandler : IQueryHandler<GetRideByIdQuery, RideResponse>
{
    private readonly IRideRepository _rideRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly TimeProvider _timeProvider;

    public GetRideByIdQueryHandler(
        IRideRepository rideRepository,
        ICurrentUserService currentUserService,
        TimeProvider timeProvider)
    {
        _rideRepository = rideRepository;
        _currentUserService = currentUserService;
        _timeProvider = timeProvider;
    }

    public async Task<Result<RideResponse>> Handle(GetRideByIdQuery request, CancellationToken cancellationToken)
    {
        var ride = await _rideRepository.GetByIdAsync(request.RideId, cancellationToken);

        if (ride is null ||
            (!_currentUserService.IsInRole("Admin") &&
             ride.RiderId != _currentUserService.UserId &&
             ride.DriverId != _currentUserService.UserId))
        {
            return Result.Failure<RideResponse>("Ride not found.", ResultErrorType.NotFound);
        }
        double? duration = null;
        if (ride.StartedAt.HasValue)
        {
            duration = (_timeProvider.GetUtcNow() - ride.StartedAt.Value).TotalMinutes;
        }

        var response = new RideResponse(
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
        );
        return Result.Success(response);
    }
}