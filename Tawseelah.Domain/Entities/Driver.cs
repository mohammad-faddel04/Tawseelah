using System;
using Tawseelah.Domain.Enums;
using Tawseelah.Domain.Events;
using Tawseelah.Domain.Shared;
using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Domain.Entities;

public sealed class Driver : AggregateRoot
{
    public Guid Id { get; private set; }
    public string FirstName { get; private set; } = null!;
    public string LastName { get; private set; } = null!;
    public string PhoneNumber { get; private set; } = null!;
    public Guid VehicleId { get; private set; }
    public Money EarningsBalance { get; private set; } = null!;
    public int TotalRatingScore { get; private set; }
    public int TotalRatedTrips { get; private set; }
    public int TotalAcceptedRides { get; private set; }
    public int TotalDeclinedRides { get; private set; }
    public int TotalCanceledRides { get; private set; }
    public bool IsActive { get; private set; }
    public DriverStatus Status { get; private set; }
    public Location? CurrentLocation { get; private set; }
    public DateTimeOffset? LocationUpdatedAt { get; private set; }
    public DateTimeOffset? LicenseExpiryDate { get; private set; }
    public DateTimeOffset? InsuranceExpiryDate { get; private set; }

    public int Version { get; private set; }

    public double AverageRating => TotalRatedTrips == 0 ? 5.0 : (double)TotalRatingScore / TotalRatedTrips;
    public double AcceptanceRate =>
        TotalAcceptedRides + TotalDeclinedRides == 0
            ? 0d
            : (double)TotalAcceptedRides / (TotalAcceptedRides + TotalDeclinedRides);
    public double CancellationRate =>
        TotalAcceptedRides == 0
            ? 0d
            : (double)TotalCanceledRides / TotalAcceptedRides;

    private Driver()
    {
    }

    private Driver(Guid authId, string firstName, string lastName, string phoneNumber, Guid vehicleId)
    {
        Id = authId;
        FirstName = firstName;
        LastName = lastName;
        PhoneNumber = phoneNumber;
        VehicleId = vehicleId;
        EarningsBalance = Money.Zero;
        TotalRatingScore = 0;
        TotalRatedTrips = 0;
        TotalAcceptedRides = 0;
        TotalDeclinedRides = 0;
        TotalCanceledRides = 0;
        IsActive = true;
        Status = DriverStatus.Offline;
    }

    public static Result<Driver> Create(
        Guid authId,
        string firstName,
        string lastName,
        string phoneNumber,
        Guid vehicleId,
        DateTimeOffset registeredAt)
    {
        if (authId == Guid.Empty)
            return Result.Failure<Driver>("Identity ID cannot be empty.");

        if (vehicleId == Guid.Empty)
            return Result.Failure<Driver>("Vehicle ID cannot be empty.");

        if (string.IsNullOrWhiteSpace(firstName))
            return Result.Failure<Driver>("First name cannot be empty.");

        if (string.IsNullOrWhiteSpace(lastName))
            return Result.Failure<Driver>("Last name cannot be empty.");

        if (string.IsNullOrWhiteSpace(phoneNumber))
            return Result.Failure<Driver>("Phone number cannot be empty.");

        var driver = new Driver(authId, firstName, lastName, phoneNumber, vehicleId);
        driver.AddDomainEvent(new DriverRegisteredDomainEvent(driver.Id, registeredAt));
        return Result.Success(driver);
    }

    public Result RecordRideAccepted(DateTimeOffset timestamp)
    {
        TotalAcceptedRides++;
        Version++; // Increment the concurrency token when persistent ride metrics change.
        AddDomainEvent(new DriverRideMetricsUpdatedDomainEvent(
            Id, TotalAcceptedRides, TotalDeclinedRides, TotalCanceledRides, timestamp));
        return Result.Success();
    }

    public Result RecordRideDeclined(DateTimeOffset timestamp)
    {
        TotalDeclinedRides++;
        Version++; // Increment the concurrency token when persistent ride metrics change.
        AddDomainEvent(new DriverRideMetricsUpdatedDomainEvent(
            Id, TotalAcceptedRides, TotalDeclinedRides, TotalCanceledRides, timestamp));
        return Result.Success();
    }

    public Result RecordRideCanceled(DateTimeOffset timestamp)
    {
        TotalCanceledRides++;
        Version++; // Increment the concurrency token when persistent ride metrics change.
        AddDomainEvent(new DriverRideMetricsUpdatedDomainEvent(
            Id, TotalAcceptedRides, TotalDeclinedRides, TotalCanceledRides, timestamp));
        return Result.Success();
    }

    public Result ValidateActive()
    {
        return IsActive
            ? Result.Success()
            : Result.Failure("Driver is inactive.");
    }

    public Result ValidateCanAcceptRide(Guid vehicleId)
    {
        var activeResult = ValidateCanBecomeBusy();
        if (activeResult.IsFailure)
            return activeResult;

        if (VehicleId != vehicleId)
            return Result.Failure("This vehicle does not belong to the driver.");

        return Result.Success();
    }

    private Result ValidateCanBecomeBusy()
    {
        var activeResult = ValidateActive();
        if (activeResult.IsFailure)
            return activeResult;

        return Status == DriverStatus.Online
            ? Result.Success()
            : Result.Failure("Only an online driver can become busy.");
    }

    public Result ValidateCanStartTrip()
    {
        var activeResult = ValidateActive();
        if (activeResult.IsFailure)
            return activeResult;

        return Status == DriverStatus.Busy
            ? Result.Success()
            : Result.Failure("Only a busy driver can start a trip.");
    }

    public Result ValidateCanBecomeAvailableAfterTrip()
    {
        var activeResult = ValidateActive();
        if (activeResult.IsFailure)
            return activeResult;

        return Status == DriverStatus.OnTrip
            ? Result.Success()
            : Result.Failure("Only a driver on a trip can become available after it.");
    }

    public Result ValidateCanBecomeAvailableAfterCancellation()
    {
        var activeResult = ValidateActive();
        if (activeResult.IsFailure)
            return activeResult;

        return Status == DriverStatus.Busy
            ? Result.Success()
            : Result.Failure("Only a busy driver can become available after a cancelled ride.");
    }

    public Result UpdateComplianceDocuments(
        DateTimeOffset licenseExpiry,
        DateTimeOffset insuranceExpiry,
        DateTimeOffset timestamp)
    {
        LicenseExpiryDate = licenseExpiry;
        InsuranceExpiryDate = insuranceExpiry;
        Version++; // Increment the concurrency token when compliance data changes.

        AddDomainEvent(new DriverComplianceDocumentsUpdatedDomainEvent(
            Id, licenseExpiry, insuranceExpiry, timestamp));
        return Result.Success();
    }

    public Result UpdatePhoneNumber(string newPhoneNumber, DateTimeOffset timestamp)
    {
        if (string.IsNullOrWhiteSpace(newPhoneNumber))
            return Result.Failure("Phone number cannot be empty.");

        PhoneNumber = newPhoneNumber;
        Version++; // Increment the concurrency token when the profile changes.
        AddDomainEvent(new DriverPhoneNumberUpdatedDomainEvent(Id, timestamp));
        return Result.Success();
    }

    public Result ChangeVehicle(Guid newVehicleId, DateTimeOffset timestamp)
    {
        if (newVehicleId == Guid.Empty)
            return Result.Failure("Vehicle ID cannot be empty.");

        if (VehicleId == newVehicleId)
            return Result.Success();

        var previousVehicleId = VehicleId;
        VehicleId = newVehicleId;
        Version++; // Increment the concurrency token when the assigned vehicle changes.

        AddDomainEvent(new DriverVehicleChangedDomainEvent(
            Id, previousVehicleId, newVehicleId, timestamp));
        return Result.Success();
    }

    public Result SetOnline(DateTimeOffset timestamp)
    {
        if (!IsActive)
            return Result.Failure("Inactive driver cannot go online.");

        if (Status != DriverStatus.Offline)
            return Result.Failure("Only an offline driver can go online.");

        if ((LicenseExpiryDate.HasValue && timestamp > LicenseExpiryDate.Value) ||
            (InsuranceExpiryDate.HasValue && timestamp > InsuranceExpiryDate.Value))
        {
            return Result.Failure("Driver documents are expired. Cannot go online.");
        }

        Status = DriverStatus.Online;
        Version++; // Increment the concurrency token when the driver status changes.
        AddDomainEvent(new DriverWentOnlineDomainEvent(Id, timestamp));
        return Result.Success();
    }

    public Result SetOffline(DateTimeOffset timestamp)
    {
        if (Status == DriverStatus.Suspended)
            return Result.Failure("A suspended driver cannot change availability.");

        if (Status is DriverStatus.Busy or DriverStatus.OnTrip)
            return Result.Failure("A driver with an assigned ride cannot go offline.");

        if (Status == DriverStatus.Offline)
        return Result.Success();
        
        Status = DriverStatus.Offline;
        Version++; // Increment the concurrency token when the driver status changes.
        AddDomainEvent(new DriverWentOfflineDomainEvent(Id, timestamp));
        return Result.Success();
    }

    public Result SetBusy(DateTimeOffset timestamp)
    {
        var validationResult = ValidateCanBecomeBusy();
        if (validationResult.IsFailure)
            return validationResult;

        Status = DriverStatus.Busy;
        Version++; // Increment the concurrency token when the driver status changes.
        AddDomainEvent(new DriverBecameBusyDomainEvent(Id, timestamp));
        return Result.Success();
    }

    public Result SetOnTrip(DateTimeOffset timestamp)
    {
        var validationResult = ValidateCanStartTrip();
        if (validationResult.IsFailure)
            return validationResult;

        Status = DriverStatus.OnTrip;
        Version++; // Increment the concurrency token when the driver status changes.
        AddDomainEvent(new DriverStartedTripDomainEvent(Id, timestamp));
        return Result.Success();
    }

    public Result SetAvailableAfterTrip(DateTimeOffset timestamp)
    {
        var validationResult = ValidateCanBecomeAvailableAfterTrip();
        if (validationResult.IsFailure)
            return validationResult;

        Status = DriverStatus.Online;
        Version++; // Increment the concurrency token when the driver status changes.
        AddDomainEvent(new DriverAvailableAfterTripDomainEvent(Id, timestamp));
        return Result.Success();
    }

    public Result SetAvailableAfterCancellation(DateTimeOffset timestamp)
    {
        var validationResult = ValidateCanBecomeAvailableAfterCancellation();
        if (validationResult.IsFailure)
            return validationResult;

        Status = DriverStatus.Online;
        Version++; // Increment the concurrency token when the driver status changes.
        AddDomainEvent(new DriverAvailableAfterCancellationDomainEvent(Id, timestamp));
        return Result.Success();
    }

    public Result UpdateLocation(Location location, DateTimeOffset updatedAt)
    {
        ArgumentNullException.ThrowIfNull(location);
        if (Status is DriverStatus.Offline or DriverStatus.Suspended)
            return Result.Failure("Only an available driver or an active-trip driver can share location.");

        if (LocationUpdatedAt.HasValue && updatedAt < LocationUpdatedAt.Value)
            return Result.Failure("Location timestamps cannot move backwards.");

        CurrentLocation = location;
        LocationUpdatedAt = updatedAt;
        // Location updates intentionally do not increment Version; they are high-frequency telemetry.
        AddDomainEvent(new DriverLocationUpdatedDomainEvent(Id, location, updatedAt));
        return Result.Success();
    }

    public Result Suspend(DateTimeOffset timestamp)
    {
        Status = DriverStatus.Suspended;
        IsActive = false;
        Version++; // Increment the concurrency token when the driver is suspended.
        AddDomainEvent(new DriverSuspendedDomainEvent(Id, timestamp));
        return Result.Success();
    }

    public Result RecordRating(RideRating rating, DateTimeOffset timestamp)
    {
        ArgumentNullException.ThrowIfNull(rating);

        if (rating.RatedUserId != Id)
            return Result.Failure("The rating is not addressed to this driver.");

        TotalRatingScore += rating.Stars;
        TotalRatedTrips += 1;
        Version++; // Increment the concurrency token when rating totals change.
        AddDomainEvent(new DriverRatingRecordedDomainEvent(Id, rating.RideId, rating.Stars, timestamp));
        return Result.Success();
    }

    public Result AddEarnings(Money amount, DateTimeOffset timestamp)
    {
        ArgumentNullException.ThrowIfNull(amount);

        if (amount.Amount <= 0m)
            return Result.Failure("Amount must be positive.");

        var balanceResult = EarningsBalance.Add(amount);
        if (balanceResult.IsFailure)
            return Result.Failure(balanceResult.Error);

        EarningsBalance = balanceResult.Value;
        Version++; // Increment the concurrency token when earnings change.
        AddDomainEvent(new DriverEarningsAddedDomainEvent(Id, amount, EarningsBalance, timestamp));
        return Result.Success();
    }

    public Result CashOutEarnings(Money amount, DateTimeOffset timestamp)
    {
        ArgumentNullException.ThrowIfNull(amount);

        if (amount.Amount <= 0m)
            return Result.Failure("Amount must be positive.");

        if (EarningsBalance.Amount < amount.Amount)
            return Result.Failure("Insufficient earnings.");

        var balanceResult = EarningsBalance.Subtract(amount);
        if (balanceResult.IsFailure)
            return Result.Failure(balanceResult.Error);

        EarningsBalance = balanceResult.Value;
        Version++; // Increment the concurrency token when earnings change.
        AddDomainEvent(new DriverEarningsCashedOutDomainEvent(Id, amount, EarningsBalance, timestamp));
        return Result.Success();
    }

    public Result CashOutEarnings(decimal amount, string currency, DateTimeOffset timestamp)
    {
        if (!string.Equals(currency, Money.Currency, StringComparison.OrdinalIgnoreCase))
            return Result.Failure($"Only {Money.Currency} is supported.");

        var amountResult = Money.Create(amount);
        if (amountResult.IsFailure)
            return Result.Failure(amountResult.Error);

        var cashOutResult = CashOutEarnings(amountResult.Value, timestamp);
        if (cashOutResult.IsFailure)
            return cashOutResult;

        return Result.Success();
    }
}