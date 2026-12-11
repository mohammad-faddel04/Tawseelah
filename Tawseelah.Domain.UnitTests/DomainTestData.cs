using Tawseelah.Domain.Entities;
using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Domain.UnitTests;

internal static class DomainTestData
{
    public static readonly DateTimeOffset Start = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);
    public static readonly Guid RiderId = Guid.NewGuid();
    public static readonly Guid DriverId = Guid.NewGuid();
    public static readonly Guid CategoryId = Guid.NewGuid();
    public static readonly Guid VehicleId = Guid.NewGuid();

    public static Ride CreateRide()
    {
        var ride = Ride.Create(
            RiderId,
            CategoryId,
            "Pickup",
            "Dropoff",
            Location.Create(31.95, 35.91).Value,
            Location.Create(31.96, 35.92).Value,
            Money.Create(4.125m).Value,
            Start).Value;
        return ride;
    }

    public static Ride CreateCompletedRide()
    {
        var ride = CreateRide();
        AssertSuccess(ride.AcceptDriver(DriverId, VehicleId, CategoryId, Start.AddMinutes(1)));
        AssertSuccess(ride.MarkDriverArrived(DriverId, Start.AddMinutes(2)));
        AssertSuccess(ride.StartRide(DriverId, Start.AddMinutes(3)));
        AssertSuccess(ride.CompleteRide(DriverId, Start.AddMinutes(4)));
        return ride;
    }

    public static Rider CreateRider() =>
        Rider.Create(RiderId, "Rider", "Test", "rider@example.com", "+962790000000", Start).Value;

    public static Driver CreateDriver() =>
        Driver.Create(DriverId, "Driver", "Test", "+962790000001", VehicleId, Start).Value;

    public static void AssertSuccess(Tawseelah.Domain.Shared.Result result) =>
        Xunit.Assert.True(result.IsSuccess, result.Error);
}
