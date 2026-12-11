using Tawseelah.Domain.Shared;

namespace Tawseelah.Domain.ValueObjects;

public sealed record Location
{
    public double Latitude { get; }
    public double Longitude { get; }

    private Location(double latitude, double longitude)
    {
        Latitude = latitude;
        Longitude = longitude;
    }

    public static Result<Location> Create(double latitude, double longitude)
    {
        if (!double.IsFinite(latitude) || latitude is < -90d or > 90d)
            return Result.Failure<Location>("Latitude must be between -90 and 90.");

        if (!double.IsFinite(longitude) || longitude is < -180d or > 180d)
            return Result.Failure<Location>("Longitude must be between -180 and 180.");

        return Result.Success(new Location(latitude, longitude));
    }
}
