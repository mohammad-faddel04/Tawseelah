using Tawseelah.Application.Features.Payment.Command.CreatePayment;
using Tawseelah.Application.Features.Rides.Commands.RateRide;
using Tawseelah.Application.Features.Rides.Commands.RequestRide;
using Tawseelah.Application.Features.Rider.Command.AddFundsToWallet;

namespace Tawseelah.Application.UnitTests;

public sealed class ValidatorTests
{
    [Fact]
    public void Request_ride_validator_rejects_invalid_coordinates_and_missing_category()
    {
        var validator = new RequestRideCommandValidator();
        var command = new RequestRideCommand(
            91,
            0,
            "Pickup",
            0,
            181,
            "Dropoff",
            Guid.Empty);

        var result = validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(command.PickupLatitude));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(command.DropoffLongitude));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(command.RequestedCategoryId));
    }

    [Fact]
    public void Create_payment_validator_enforces_idempotency_key_length()
    {
        var validator = new CreatePaymentCommandValidator();

        Assert.False(validator.Validate(new CreatePaymentCommand(Guid.NewGuid(), "")).IsValid);
        Assert.False(validator.Validate(new CreatePaymentCommand(
            Guid.NewGuid(),
            new string('k', 101))).IsValid);
        Assert.True(validator.Validate(new CreatePaymentCommand(
            Guid.NewGuid(),
            new string('k', 100))).IsValid);
    }

    [Fact]
    public void Wallet_validator_rejects_nonpositive_amounts_and_empty_rider()
    {
        var validator = new AddFundsToWalletCommandValidator();

        Assert.False(validator.Validate(new AddFundsToWalletCommand(Guid.Empty, 0m)).IsValid);
        Assert.True(validator.Validate(new AddFundsToWalletCommand(Guid.NewGuid(), 0.001m)).IsValid);
    }

    [Fact]
    public void Ride_rating_validator_accepts_only_one_to_five_stars()
    {
        var validator = new RateRideCommandValidator();

        Assert.False(validator.Validate(new RateRideCommand(Guid.NewGuid(), 0)).IsValid);
        Assert.True(validator.Validate(new RateRideCommand(Guid.NewGuid(), 5)).IsValid);
    }
}
