using Tawseelah.Domain.Entities;
using Tawseelah.Domain.Enums;
using Tawseelah.Domain.Events;
using Tawseelah.Domain.Shared;
using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Domain.UnitTests;

public sealed class RiderDriverAggregateTests
{
    [Fact]
    public void Rider_wallet_rejects_nonpositive_and_insufficient_operations_without_mutation()
    {
        var rider = DomainTestData.CreateRider();

        Assert.True(rider.AddFunds(Money.Create(0m).Value, DomainTestData.Start).IsFailure);
        Assert.True(rider.AddFunds(Money.Create(5m).Value, DomainTestData.Start).IsSuccess);
        Assert.True(rider.DeductFunds(Money.Create(6m).Value, DomainTestData.Start).IsFailure);
        Assert.True(rider.DeductFunds(Money.Create(0m).Value, DomainTestData.Start).IsFailure);
        Assert.Equal(5m, rider.WalletBalance.Amount);
        Assert.Equal(1, rider.Version);
        Assert.Single(rider.WalletTransactions);

        Assert.True(rider.DeductFunds(Money.Create(2m).Value, DomainTestData.Start).IsSuccess);
        Assert.Equal(3m, rider.WalletBalance.Amount);
        Assert.Equal(2, rider.Version);
    }

    [Fact]
    public void Rider_refuses_a_second_active_ride_as_a_conflict()
    {
        var validation = DomainTestData.CreateRider().ValidateCanRequestRide(hasActiveRide: true);

        Assert.True(validation.IsFailure);
        Assert.Equal(ResultErrorType.Conflict, validation.ErrorType);
    }

    [Fact]
    public void Driver_availability_earnings_and_version_changes_follow_state_rules()
    {
        var driver = DomainTestData.CreateDriver();

        Assert.True(driver.SetOffline(DomainTestData.Start).IsSuccess);
        Assert.Equal(0, driver.Version);
        Assert.True(driver.SetOnline(DomainTestData.Start).IsSuccess);
        Assert.Equal(DriverStatus.Online, driver.Status);
        Assert.Equal(1, driver.Version);
        Assert.True(driver.SetOffline(DomainTestData.Start.AddMinutes(1)).IsSuccess);
        Assert.Equal(DriverStatus.Offline, driver.Status);
        Assert.Equal(2, driver.Version);
        Assert.True(driver.SetOnline(DomainTestData.Start.AddMinutes(2)).IsSuccess);
        Assert.True(driver.AddEarnings(Money.Create(7.5m).Value, DomainTestData.Start).IsSuccess);
        Assert.Equal(7.5m, driver.EarningsBalance.Amount);
        Assert.Equal(4, driver.Version);

        Assert.True(driver.Suspend(DomainTestData.Start.AddMinutes(3)).IsSuccess);
        Assert.Equal(DriverStatus.Suspended, driver.Status);
        Assert.False(driver.IsActive);
        Assert.Equal(5, driver.Version);
        Assert.True(driver.SetOnline(DomainTestData.Start.AddMinutes(4)).IsFailure);
    }

    [Fact]
    public void Driver_rejects_invalid_earnings_and_currency_cashout()
    {
        var driver = DomainTestData.CreateDriver();

        Assert.True(driver.AddEarnings(Money.Create(0m).Value, DomainTestData.Start).IsFailure);
        Assert.True(driver.CashOutEarnings(1m, "USD", DomainTestData.Start).IsFailure);
        Assert.Equal(0m, driver.EarningsBalance.Amount);
        Assert.Equal(0, driver.Version);
    }

    [Fact]
    public void Location_telemetry_does_not_increment_driver_concurrency_version()
    {
        var driver = DomainTestData.CreateDriver();
        DomainTestData.AssertSuccess(driver.SetOnline(DomainTestData.Start));
        var version = driver.Version;

        Assert.True(driver.UpdateLocation(
            Location.Create(31.95, 35.91).Value,
            DomainTestData.Start.AddMinutes(1)).IsSuccess);
        Assert.Equal(version, driver.Version);
        Assert.True(driver.UpdateLocation(
            Location.Create(31.96, 35.92).Value,
            DomainTestData.Start).IsFailure);
        Assert.Equal(version, driver.Version);
    }
}
