using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Infrastructure.External;

internal static class GeoDistance
{
    private const double EarthRadiusKm = 6371.0;

    public static double CalculateKm(Location from, Location to)
    {
        var dLat = DegreesToRadians(to.Latitude - from.Latitude);
        var dLon = DegreesToRadians(to.Longitude - from.Longitude);

        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
              + Math.Cos(DegreesToRadians(from.Latitude))
              * Math.Cos(DegreesToRadians(to.Latitude))
              * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return EarthRadiusKm * c;
    }

    private static double DegreesToRadians(double degrees) => degrees * Math.PI / 180.0;
}