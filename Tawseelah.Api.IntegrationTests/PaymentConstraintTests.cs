using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Tawseelah.Domain.Entities;
using Tawseelah.Domain.ValueObjects;
using Tawseelah.Infrastructure.Persistence;

namespace Tawseelah.Api.IntegrationTests;

[Collection(ApiTestCollection.Name)]
public sealed class PaymentConstraintTests(ApiTestFixture fixture)
{
    [Fact]
    public async Task PostgreSql_rejects_duplicate_ride_and_idempotency_keys()
    {
        var actors = await fixture.CreateActorsAsync();
        var rideId = await fixture.CreateRideAsync(actors.RiderId, actors.CategoryId);
        var firstKey = $"unique-key-{Guid.NewGuid():N}";
        var firstPayment = Payment.Create(
            rideId,
            actors.RiderId,
            Money.Create(4m).Value,
            firstKey,
            DateTimeOffset.UtcNow).Value;
        var secondPayment = Payment.Create(
            rideId,
            actors.RiderId,
            Money.Create(4m).Value,
            $"different-key-{Guid.NewGuid():N}",
            DateTimeOffset.UtcNow).Value;
        var otherRideId = await fixture.CreateRideAsync(actors.RiderId, actors.CategoryId);
        var thirdPaymentWithSameKey = Payment.Create(
            otherRideId,
            actors.RiderId,
            Money.Create(4m).Value,
            firstKey,
            DateTimeOffset.UtcNow).Value;

        await using var scope = fixture.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        dbContext.Payments.Add(firstPayment);
        await dbContext.SaveChangesAsync();

        dbContext.Payments.Add(secondPayment);
        await Assert.ThrowsAsync<DbUpdateException>(() => dbContext.SaveChangesAsync());
        dbContext.ChangeTracker.Clear();

        dbContext.Payments.Add(thirdPaymentWithSameKey);
        await Assert.ThrowsAsync<DbUpdateException>(() => dbContext.SaveChangesAsync());
    }
}
