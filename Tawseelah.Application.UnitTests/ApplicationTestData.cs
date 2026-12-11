using Tawseelah.Domain.Entities;
using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Application.UnitTests;

internal static class ApplicationTestData
{
    public static readonly DateTimeOffset Start = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

    public static Ride CreateCompletedRide(Guid? riderId = null, Guid? driverId = null)
    {
        var rider = riderId ?? Guid.NewGuid();
        var driver = driverId ?? Guid.NewGuid();
        var category = Guid.NewGuid();
        var vehicleId = Guid.NewGuid();
        var ride = Ride.Create(
            rider,
            category,
            "Pickup",
            "Dropoff",
            Location.Create(31.95, 35.91).Value,
            Location.Create(31.96, 35.92).Value,
            Money.Create(4.5m).Value,
            Start).Value;
        AssertSuccess(ride.AcceptDriver(driver, vehicleId, category, Start.AddMinutes(1)));
        AssertSuccess(ride.MarkDriverArrived(driver, Start.AddMinutes(2)));
        AssertSuccess(ride.StartRide(driver, Start.AddMinutes(3)));
        AssertSuccess(ride.CompleteRide(driver, Start.AddMinutes(4)));
        return ride;
    }

    public static Driver CreateDriver(Guid? driverId = null) =>
        Driver.Create(
            driverId ?? Guid.NewGuid(),
            "Driver",
            "Test",
            "+962790000000",
            Guid.NewGuid(),
            Start).Value;

    private static void AssertSuccess(Tawseelah.Domain.Shared.Result result) =>
        Xunit.Assert.True(result.IsSuccess, result.Error);
}
