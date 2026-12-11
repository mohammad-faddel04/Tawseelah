using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tawseelah.Domain.Entities;
using Tawseelah.Domain.ValueObjects;
using Tawseelah.Infrastructure.Persistence;

namespace Tawseelah.Api.IntegrationTests;

[Collection(ApiTestCollection.Name)]
public sealed class SecurityAndRealtimeTests(ApiTestFixture fixture)
{
    [Fact]
    public async Task Ownership_and_role_guards_reject_cross_user_and_non_admin_requests()
    {
        var actors = await fixture.CreateActorsAsync();
        var otherRiderId = Guid.NewGuid();
        await fixture.ReadAsync(async db =>
        {
            db.Riders.Add(Rider.Create(
                otherRiderId,
                "Other",
                "Rider",
                $"{otherRiderId:N}@example.com",
                $"+962{Random.Shared.Next(100000000, 999999999)}",
                DateTimeOffset.UtcNow).Value);
            await db.SaveChangesAsync();
            return true;
        });
        var otherRideId = await fixture.CreateRideAsync(otherRiderId, actors.CategoryId);
        using var riderClient = fixture.CreateClient("Rider", actors.RiderId);

        Assert.Equal(HttpStatusCode.Unauthorized,
            (await fixture.Client.GetAsync($"/api/riders/{actors.RiderId}")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden,
            (await riderClient.GetAsync($"/api/riders/{otherRiderId}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,
            (await riderClient.GetAsync($"/api/rides/{otherRideId}")).StatusCode);

        var payForAnotherRider = await riderClient.PostAsJsonAsync(
            "/api/payments",
            new { rideId = otherRideId, idempotencyKey = Guid.NewGuid().ToString("N") });
        Assert.Equal(HttpStatusCode.NotFound, payForAnotherRider.StatusCode);

        var createCategory = await riderClient.PostAsJsonAsync(
            "/api/vehicle-categories",
            new { name = "Unauthorized", baseFare = 1m, pricePerKm = 1m, pricePerMinute = 1m });
        Assert.Equal(HttpStatusCode.Forbidden, createCategory.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden,
            (await riderClient.PatchAsync($"/api/drivers/{actors.DriverId}/suspend", null)).StatusCode);
    }

    [Fact]
    public async Task Admin_can_grant_subscription_to_existing_rider_only()
    {
        var actors = await fixture.CreateActorsAsync();
        using var riderClient = fixture.CreateClient("Rider", actors.RiderId);
        using var adminClient = fixture.CreateClient("Admin", TestActors.AdminId);
        var request = new
        {
            riderId = actors.RiderId,
            discountPercentage = 10m,
            expiryDate = DateTimeOffset.UtcNow.AddDays(30)
        };

        var riderResponse = await riderClient.PostAsJsonAsync("/api/subscriptions", request);
        Assert.Equal(HttpStatusCode.Forbidden, riderResponse.StatusCode);

        var grantResponse = await adminClient.PostAsJsonAsync("/api/subscriptions", request);
        Assert.Equal(HttpStatusCode.Created, grantResponse.StatusCode);

        var missingRiderResponse = await adminClient.PostAsJsonAsync(
            "/api/subscriptions",
            request with { riderId = Guid.NewGuid() });
        Assert.Equal(HttpStatusCode.NotFound, missingRiderResponse.StatusCode);

        var subscriptionRiderId = await fixture.ReadAsync(async db =>
            await db.Subscriptions
                .AsNoTracking()
                .Where(subscription => subscription.RiderId == actors.RiderId)
                .Select(subscription => subscription.RiderId)
                .SingleAsync());
        Assert.Equal(actors.RiderId, subscriptionRiderId);
    }

    [Fact]
    public async Task Ride_hub_allows_participants_and_rejects_unrelated_users()
    {
        var actors = await fixture.CreateActorsAsync();
        var rideId = await fixture.CreateRideAsync(actors.RiderId, actors.CategoryId);
        var unrelatedUserId = Guid.NewGuid();

        await using var participant = await ConnectAsync("Rider", actors.RiderId);
        await participant.InvokeAsync("JoinRide", rideId);

        await using var unrelated = await ConnectAsync("Rider", unrelatedUserId);
        await Assert.ThrowsAsync<HubException>(() => unrelated.InvokeAsync("JoinRide", rideId));
        await Assert.ThrowsAsync<HubException>(() =>
            unrelated.InvokeAsync("JoinDriverChannel", actors.DriverId));
    }

    [Fact]
    public async Task Driver_location_is_cached_then_evicted_on_offline_and_suspension()
    {
        var actors = await fixture.CreateActorsAsync();
        using var driverClient = fixture.CreateClient("Driver", actors.DriverId);
        using var adminClient = fixture.CreateClient("Admin", TestActors.AdminId);
        var pickup = Location.Create(31.95, 35.91).Value;

        await driverClient.PatchAsync($"/api/drivers/{actors.DriverId}/go-online", null);
        var updateLocation = await driverClient.PutAsJsonAsync(
            $"/api/drivers/{actors.DriverId}/location",
            new { latitude = pickup.Latitude, longitude = pickup.Longitude });
        Assert.Equal(HttpStatusCode.NoContent, updateLocation.StatusCode);
        Assert.Contains(await NearbyDriverIdsAsync(pickup), id => id == actors.DriverId);

        Assert.Equal(HttpStatusCode.NoContent,
            (await driverClient.PatchAsync($"/api/drivers/{actors.DriverId}/go-offline", null)).StatusCode);
        Assert.DoesNotContain(await NearbyDriverIdsAsync(pickup), id => id == actors.DriverId);

        await driverClient.PatchAsync($"/api/drivers/{actors.DriverId}/go-online", null);
        await driverClient.PutAsJsonAsync(
            $"/api/drivers/{actors.DriverId}/location",
            new { latitude = pickup.Latitude, longitude = pickup.Longitude });
        Assert.Contains(await NearbyDriverIdsAsync(pickup), id => id == actors.DriverId);

        Assert.Equal(HttpStatusCode.NoContent,
            (await adminClient.PatchAsync($"/api/drivers/{actors.DriverId}/suspend", null)).StatusCode);
        Assert.DoesNotContain(await NearbyDriverIdsAsync(pickup), id => id == actors.DriverId);
    }

    private async Task<HubConnection> ConnectAsync(string role, Guid userId)
    {
        var token = fixture.Services.GetRequiredService<Tawseelah.Application.Abstractions.IJwtTokenGenerator>()
            .GenerateToken(userId, role).AccessToken;
        var server = fixture.Server;
        var connection = new HubConnectionBuilder()
            .WithUrl(new Uri(server.BaseAddress, "/hubs/rides"), options =>
            {
                options.AccessTokenProvider = () => Task.FromResult<string?>(token);
                options.Transports = HttpTransportType.LongPolling;
                options.HttpMessageHandlerFactory = _ => server.CreateHandler();
            })
            .Build();
        await connection.StartAsync();
        return connection;
    }

    private async Task<IReadOnlyList<Guid>> NearbyDriverIdsAsync(Location pickup)
    {
        var cache = fixture.Services.GetRequiredService<Tawseelah.Application.Abstractions.IDriverLocationCache>();
        var nearby = await cache.GetNearbyActiveDriversAsync(pickup, 5);
        return nearby.Select(driver => driver.DriverId).ToArray();
    }
}
