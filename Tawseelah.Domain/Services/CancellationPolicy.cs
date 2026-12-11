using Tawseelah.Domain.Entities;
using Tawseelah.Domain.Enums;
using Tawseelah.Domain.Shared;
using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Domain.Services;

public sealed class CancellationPolicy
{
    private readonly Money _riderNoShowFee;
    private readonly TimeSpan _driverWaitBeforeNoShow;

    public CancellationPolicy(
        Money riderNoShowFee,
        TimeSpan driverWaitBeforeNoShow)
    {
        _riderNoShowFee = riderNoShowFee
            ?? throw new ArgumentNullException(nameof(riderNoShowFee));

        if (driverWaitBeforeNoShow <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(
                nameof(driverWaitBeforeNoShow),
                "The driver wait duration must be greater than zero.");

        _driverWaitBeforeNoShow = driverWaitBeforeNoShow;
    }

    public Result<Money> GetRiderCancellationFee(Ride ride, DateTimeOffset cancelledAt)
    {
        ArgumentNullException.ThrowIfNull(ride);

        if (ride.Status == RideStatus.Requested)
            return Result.Success(Money.Zero);

        if (ride.Status is not (RideStatus.Accepted or RideStatus.DriverArrived) || !ride.AcceptedAt.HasValue)
            return Result.Failure<Money>("The cancellation fee can only be evaluated for an accepted active ride.");

        if (cancelledAt < ride.AcceptedAt.Value)
            return Result.Failure<Money>("Cancellation cannot be earlier than driver acceptance.");

        var fee = cancelledAt - ride.AcceptedAt.Value >= _driverWaitBeforeNoShow
            ? _riderNoShowFee
            : Money.Zero;
        return Result.Success(fee);
    }

    public Result<Money> GetRiderNoShowFee(Ride ride, DateTimeOffset noShowAt)
    {
        ArgumentNullException.ThrowIfNull(ride);

        if (ride.Status != RideStatus.DriverArrived)
            return Result.Failure<Money>("A rider can only be marked as a no-show after the driver arrives.");

        if (!ride.DriverArrivedAt.HasValue)
            return Result.Failure<Money>("A rider no-show requires a recorded driver arrival time.");

        if (noShowAt - ride.DriverArrivedAt.Value < _driverWaitBeforeNoShow)
            return Result.Failure<Money>("The driver wait duration has not elapsed; the rider cannot be marked as a no-show.");

        return Result.Success(_riderNoShowFee);
    }

    public Result<Money> CancelAsRiderNoShow(
        Ride ride,
        Guid driverId,
        DateTimeOffset noShowAt)
    {
        var fee = GetRiderNoShowFee(ride, noShowAt);
        if (fee.IsFailure)
            return Result.Failure<Money>(fee.Error);

        var cancellation = ride.MarkRiderNoShow(driverId, noShowAt);
        if (cancellation.IsFailure)
            return Result.Failure<Money>(cancellation.Error);

        return Result.Success(fee.Value);
    }
}
