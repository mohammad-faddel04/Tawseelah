using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Testcontainers.PostgreSql;
using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Entities;
using Tawseelah.Domain.ValueObjects;
using Tawseelah.Infrastructure.Persistence;

namespace Tawseelah.Api.IntegrationTests;

public sealed class ApiTestFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder()
        .WithImage("postgres:16-alpine")
        .Build();

    private TestApiFactory? _factory;

    public HttpClient Client { get; private set; } = null!;
    public RecordingRideUpdatesPublisher Publisher =>
        _factory!.Services.GetRequiredService<RecordingRideUpdatesPublisher>();
    public TestServer Server => _factory!.Server;
    public ConcurrentSaveBarrier SaveBarrier =>
        _factory!.Services.GetRequiredService<ConcurrentSaveBarrier>();
    public IServiceProvider Services => _factory!.Services;

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();
        _factory = new TestApiFactory(_postgres.GetConnectionString());
        Client = _factory.CreateClient();

        await using var scope = _factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await dbContext.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        Client.Dispose();
        if (_factory is not null)
            await _factory.DisposeAsync();
        await _postgres.DisposeAsync();
    }

    public HttpClient CreateClient(string role, Guid userId)
    {
        var client = _factory!.CreateClient();
        var tokenGenerator = _factory.Services.GetRequiredService<IJwtTokenGenerator>();
        var token = tokenGenerator.GenerateToken(userId, role);
        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token.AccessToken);
        return client;
    }

    public async Task<TestActors> CreateActorsAsync(decimal walletBalance = 0m)
    {
        var riderId = Guid.NewGuid();
        var driverId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        var rider = Rider.Create(
            riderId,
            "Rider",
            "Integration",
            $"{riderId:N}@example.com",
            $"+962{Random.Shared.Next(100000000, 999999999)}",
            now).Value;
        if (walletBalance > 0)
            Assert.True(rider.AddFunds(Money.Create(walletBalance).Value, now).IsSuccess);

        var category = VehicleCategory.Create(
            $"Category-{Guid.NewGuid():N}",
            Money.Create(1m).Value,
            Money.Create(0.5m).Value,
            Money.Create(0.1m).Value,
            now).Value;
        var vehicle = Vehicle.Create(
            category.Id,
            "Test",
            "Vehicle",
            $"P{Guid.NewGuid():N}"[..10],
            "Blue",
            now).Value;
        var driver = Driver.Create(
            driverId,
            "Driver",
            "Integration",
            $"+962{Random.Shared.Next(100000000, 999999999)}",
            vehicle.Id,
            now).Value;

        await using var scope = _factory!.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        dbContext.AddRange(rider, category, vehicle, driver);
        await dbContext.SaveChangesAsync();

        return new TestActors(riderId, driverId, category.Id, vehicle.Id);
    }

    public async Task<Guid> CreateRideAsync(Guid riderId, Guid categoryId)
    {
        var ride = Ride.Create(
            riderId,
            categoryId,
            "Seed pickup",
            "Seed dropoff",
            Location.Create(31.95, 35.91).Value,
            Location.Create(31.96, 35.92).Value,
            Money.Create(4m).Value,
            DateTimeOffset.UtcNow).Value;

        await using var scope = _factory!.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        dbContext.Rides.Add(ride);
        await dbContext.SaveChangesAsync();
        return ride.Id;
    }

    public async Task<T> ReadAsync<T>(Func<ApplicationDbContext, Task<T>> query)
    {
        await using var scope = _factory!.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        return await query(dbContext);
    }

    private sealed class TestApiFactory(string connectionString) : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.ConfigureAppConfiguration((_, configuration) =>
            {
                configuration.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:DefaultConnection"] = connectionString,
                    ["Payment:Provider"] = "Mock",
                    ["Jwt:Issuer"] = "Tawseelah.IntegrationTests",
                    ["Jwt:Audience"] = "Tawseelah.IntegrationTests",
                    ["Jwt:SigningKey"] = "integration-test-key-at-least-32-characters",
                    ["Jwt:ExpirationMinutes"] = "60",
                    ["Jwt:DevelopmentAdminUserId"] = TestActors.AdminId.ToString()
                });
            });

            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IRideUpdatesPublisher>();
                services.AddSingleton<RecordingRideUpdatesPublisher>();
                services.AddSingleton<IRideUpdatesPublisher>(provider =>
                    provider.GetRequiredService<RecordingRideUpdatesPublisher>());

                services.AddSingleton<ConcurrentSaveBarrier>();
                services.RemoveAll<IUnitOfWork>();
                services.AddScoped<IUnitOfWork, CoordinatedUnitOfWork>();
            });
        }
    }
}

public sealed record TestActors(Guid RiderId, Guid DriverId, Guid CategoryId, Guid VehicleId)
{
    public static readonly Guid AdminId = Guid.Parse("d78f9f92-e759-4cb7-bb5e-2ef91eb4a950");
}

public sealed class RecordingRideUpdatesPublisher : IRideUpdatesPublisher
{
    private readonly System.Collections.Concurrent.ConcurrentQueue<RideUpdate> _updates = new();
    private readonly System.Collections.Concurrent.ConcurrentQueue<(Guid DriverId, RideOffer Offer)> _offers = new();
    private readonly System.Collections.Concurrent.ConcurrentQueue<(Guid RideId, Guid DriverId)> _locations = new();

    public IReadOnlyList<RideUpdate> Updates => _updates.ToArray();
    public IReadOnlyList<(Guid DriverId, RideOffer Offer)> Offers => _offers.ToArray();
    public IReadOnlyList<(Guid RideId, Guid DriverId)> Locations => _locations.ToArray();

    public Task PublishRideUpdateAsync(RideUpdate update, CancellationToken cancellationToken = default)
    {
        _updates.Enqueue(update);
        return Task.CompletedTask;
    }

    public Task PublishOfferAsync(Guid driverId, RideOffer offer, CancellationToken cancellationToken = default)
    {
        _offers.Enqueue((driverId, offer));
        return Task.CompletedTask;
    }

    public Task PublishDriverLocationAsync(
        Guid rideId,
        Guid driverId,
        Location location,
        CancellationToken cancellationToken = default)
    {
        _locations.Enqueue((rideId, driverId));
        return Task.CompletedTask;
    }

    public void Clear()
    {
        while (_updates.TryDequeue(out _)) { }
        while (_offers.TryDequeue(out _)) { }
        while (_locations.TryDequeue(out _)) { }
    }
}

public sealed class ConcurrentSaveBarrier
{
    private TaskCompletionSource _release = NewSource();
    private int _expected;
    private int _arrived;
    private int _armed;

    public void Arm(int expectedParticipants)
    {
        _expected = expectedParticipants;
        _arrived = 0;
        _release = NewSource();
        Volatile.Write(ref _armed, 1);
    }

    public async Task WaitIfArmedAsync(CancellationToken cancellationToken)
    {
        if (Volatile.Read(ref _armed) == 0)
            return;

        if (Interlocked.Increment(ref _arrived) == _expected)
            _release.TrySetResult();

        await _release.Task.WaitAsync(cancellationToken);
    }

    public void Disarm()
    {
        Volatile.Write(ref _armed, 0);
        _release.TrySetResult();
    }

    private static TaskCompletionSource NewSource() =>
        new(TaskCreationOptions.RunContinuationsAsynchronously);
}

internal sealed class CoordinatedUnitOfWork(
    ApplicationDbContext dbContext,
    ConcurrentSaveBarrier barrier) : IUnitOfWork
{
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await barrier.WaitIfArmedAsync(cancellationToken);
        try
        {
            return await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new OptimisticConcurrencyException(exception);
        }
    }

    public void ClearTrackedChanges() => dbContext.ChangeTracker.Clear();
}
