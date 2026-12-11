using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tawseelah.Domain.Entities;
using Tawseelah.Domain.Enums;
using Tawseelah.Infrastructure.Persistence;

namespace Tawseelah.Api.IntegrationTests;

[Collection(ApiTestCollection.Name)]
public sealed class RidePaymentFlowTests(ApiTestFixture fixture)
{
    [Fact]
    public async Task Ride_lifecycle_persists_events_and_payment_credits_driver_once()
    {
        var actors = await fixture.CreateActorsAsync();
        fixture.Publisher.Clear();
        using var riderClient = fixture.CreateClient("Rider", actors.RiderId);
        using var driverClient = fixture.CreateClient("Driver", actors.DriverId);

        Assert.Equal(HttpStatusCode.NoContent,
            (await driverClient.PatchAsync($"/api/drivers/{actors.DriverId}/go-online", null)).StatusCode);
        var locationResponse = await driverClient.PutAsJsonAsync(
            $"/api/drivers/{actors.DriverId}/location",
            new { latitude = 31.95, longitude = 35.91 });
        Assert.Equal(HttpStatusCode.NoContent, locationResponse.StatusCode);

        var requestResponse = await riderClient.PostAsJsonAsync(
            "/api/rides/request",
            new
            {
                pickupLatitude = 31.95,
                pickupLongitude = 35.91,
                pickupAddress = "Pickup",
                dropoffLatitude = 31.96,
                dropoffLongitude = 35.92,
                dropoffAddress = "Dropoff",
                requestedCategoryId = actors.CategoryId
            });
        Assert.Equal(HttpStatusCode.Created, requestResponse.StatusCode);
        var rideId = await ReadIdAsync(requestResponse);
        Assert.Contains(fixture.Publisher.Offers, offer =>
            offer.DriverId == actors.DriverId && offer.Offer.RideId == rideId);

        var acceptResponse = await driverClient.PostAsJsonAsync(
            $"/api/rides/{rideId}/accept",
            new { vehicleId = actors.VehicleId });
        Assert.Equal(HttpStatusCode.OK, acceptResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK,
            (await driverClient.PostAsync($"/api/rides/{rideId}/arrive", null)).StatusCode);
        Assert.Equal(HttpStatusCode.OK,
            (await driverClient.PostAsync($"/api/rides/{rideId}/start", null)).StatusCode);
        Assert.Equal(HttpStatusCode.OK,
            (await driverClient.PostAsync($"/api/rides/{rideId}/complete", null)).StatusCode);

        var eventStatuses = fixture.Publisher.Updates
            .Where(update => update.RideId == rideId)
            .Select(update => update.Status)
            .ToArray();
        Assert.Equal(
            new[] { "Requested", "Accepted", "DriverArrived", "InProgress", "Completed" },
            eventStatuses);

        var idempotencyKey = $"e2e-{Guid.NewGuid():N}";
        var createPaymentResponse = await riderClient.PostAsJsonAsync(
            "/api/payments",
            new { rideId, idempotencyKey });
        Assert.True(
            createPaymentResponse.StatusCode == HttpStatusCode.Created,
            $"Create payment failed: {await createPaymentResponse.Content.ReadAsStringAsync()}");
        var paymentId = await ReadIdAsync(createPaymentResponse);

        var replayResponse = await riderClient.PostAsJsonAsync(
            "/api/payments",
            new { rideId, idempotencyKey });
        Assert.Equal(HttpStatusCode.Created, replayResponse.StatusCode);
        Assert.Equal(paymentId, await ReadIdAsync(replayResponse));

        var duplicateRidePayment = await riderClient.PostAsJsonAsync(
            "/api/payments",
            new { rideId, idempotencyKey = $"duplicate-{Guid.NewGuid():N}" });
        Assert.Equal(HttpStatusCode.Conflict, duplicateRidePayment.StatusCode);

        var captureResponse = await riderClient.PostAsync($"/api/payments/{rideId}/capture", null);
        Assert.Equal(HttpStatusCode.OK, captureResponse.StatusCode);

        var secondRideResponse = await riderClient.PostAsJsonAsync(
            "/api/rides/request",
            new
            {
                pickupLatitude = 31.95,
                pickupLongitude = 35.91,
                pickupAddress = "Second pickup",
                dropoffLatitude = 31.96,
                dropoffLongitude = 35.92,
                dropoffAddress = "Second dropoff",
                requestedCategoryId = actors.CategoryId
            });
        Assert.Equal(HttpStatusCode.Created, secondRideResponse.StatusCode);
        var secondRideId = await ReadIdAsync(secondRideResponse);

        var incompletePayment = await riderClient.PostAsJsonAsync(
            "/api/payments",
            new { rideId = secondRideId, idempotencyKey = $"incomplete-{Guid.NewGuid():N}" });
        Assert.Equal(HttpStatusCode.Conflict, incompletePayment.StatusCode);

        var keyReusedForAnotherRide = await riderClient.PostAsJsonAsync(
            "/api/payments",
            new { rideId = secondRideId, idempotencyKey });
        Assert.Equal(HttpStatusCode.Conflict, keyReusedForAnotherRide.StatusCode);

        var cancellation = await riderClient.PostAsJsonAsync(
            $"/api/rides/{secondRideId}/cancel",
            new { reason = 0 });
        Assert.Equal(HttpStatusCode.OK, cancellation.StatusCode);
        Assert.Contains(fixture.Publisher.Updates, update =>
            update.RideId == secondRideId && update.Status == "CancelledByRider");

        var ratingResponse = await riderClient.PostAsJsonAsync(
            $"/api/rides/{rideId}/rate",
            new { stars = 5 });
        Assert.Equal(HttpStatusCode.OK, ratingResponse.StatusCode);
        Assert.Contains(fixture.Publisher.Updates, update =>
            update.RideId == rideId && update.RatingStars == 5);

        var persisted = await fixture.ReadAsync(async db =>
        {
            var ride = await db.Rides.AsNoTracking().SingleAsync(entity => entity.Id == rideId);
            var payment = await db.Payments.AsNoTracking().SingleAsync(entity => entity.Id == paymentId);
            var driver = await db.Drivers.AsNoTracking().SingleAsync(entity => entity.Id == actors.DriverId);
            return (ride, payment, driver);
        });

        Assert.Equal(RideStatus.Completed, persisted.ride.Status);
        Assert.Equal(PaymentStatus.Succeeded, persisted.payment.Status);
        Assert.Equal(persisted.ride.Fare.Amount, persisted.payment.Amount.Amount);
        Assert.Equal(persisted.ride.Fare.Amount, persisted.driver.EarningsBalance.Amount);
    }

    private static async Task<Guid> ReadIdAsync(HttpResponseMessage response)
    {
        using var document = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        return document.RootElement.GetProperty("id").GetGuid();
    }
}
