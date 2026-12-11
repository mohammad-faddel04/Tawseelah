using Tawseelah.Application.Abstractions;

namespace Tawseelah.Api.Realtime;

public interface IRideClient
{
    Task RideUpdated(RideUpdate update);
    Task OfferReceived(RideOffer offer);
    Task DriverLocationUpdated(DriverLocationUpdate location);
}

public sealed record DriverLocationUpdate(
    Guid RideId,
    Guid DriverId,
    double Latitude,
    double Longitude);