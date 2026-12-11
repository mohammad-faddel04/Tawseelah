namespace Tawseelah.Domain.Enums;

public enum RideStatus
{
    Requested,
    Accepted,
    DriverArrived,
    InProgress,
    Completed,
    CancelledByRider,
    CancelledByDriver,
    CancelledBySystem,
    NoShow
}