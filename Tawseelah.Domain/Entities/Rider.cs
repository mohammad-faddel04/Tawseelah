using Tawseelah.Domain.Enums;
using Tawseelah.Domain.Events;
using Tawseelah.Domain.Shared;
using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Domain.Entities;

public sealed class Rider : AggregateRoot
{
    private readonly List<PaymentMethod> _paymentMethods = new();
    private readonly List<WalletTransaction> _walletTransactions = new();

    public string FirstName { get; private set; } = null!;
    public string LastName { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public string PhoneNumber { get; private set; } = null!;
    public int TotalRatingScore { get; private set; }
    public int TotalRatedTrips { get; private set; }
    public IReadOnlyCollection<PaymentMethod> PaymentMethods => _paymentMethods.AsReadOnly();
    public IReadOnlyCollection<WalletTransaction> WalletTransactions => _walletTransactions.AsReadOnly();
    public bool IsActive { get; private set; }
    public Money WalletBalance { get; private set; } = null!;
    public int Version { get; private set; }

    private Rider()
    {
    }

    private Rider(Guid authId, string firstName, string lastName, string email, string phoneNumber)
    {
        Id = authId;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
        TotalRatingScore = 0;
        TotalRatedTrips = 0;
        IsActive = true;
        WalletBalance = Money.Zero;
    }

    public Guid Id { get; private set; }

    public static Result<Rider> Create(
        Guid authId,
        string firstName,
        string lastName,
        string email,
        string phoneNumber,
        DateTimeOffset registeredAt)
    {
        if (authId == Guid.Empty)
            return Result.Failure<Rider>("Identity ID cannot be empty.");

        if (string.IsNullOrWhiteSpace(firstName))
            return Result.Failure<Rider>("First name cannot be empty.");

        if (string.IsNullOrWhiteSpace(lastName))
            return Result.Failure<Rider>("Last name cannot be empty.");

        if (string.IsNullOrWhiteSpace(email))
            return Result.Failure<Rider>("Email cannot be empty.");

        if (string.IsNullOrWhiteSpace(phoneNumber))
            return Result.Failure<Rider>("Phone number cannot be empty.");

        var rider = new Rider(authId, firstName, lastName, email, phoneNumber);
        rider.AddDomainEvent(new RiderRegisteredDomainEvent(rider.Id, registeredAt));
        return Result.Success(rider);
    }

    public Result ValidateCanRequestRide(bool hasActiveRide)
    {
        if (!IsActive)
            return Result.Failure("Rider account is suspended or inactive.");

        if (hasActiveRide)
            return Result.Failure(
                "You already have an active ride.",
                ResultErrorType.Conflict);

        return Result.Success();
    }

    public Result AddFunds(Money amount, DateTimeOffset timestamp)
    {
        ArgumentNullException.ThrowIfNull(amount);

        if (amount.Amount <= 0m)
            return Result.Failure("Amount must be greater than zero.");

        var transaction = WalletTransaction.Create(Id, WalletTransactionType.Credit, amount, timestamp);
        if (transaction.IsFailure)
            return Result.Failure(transaction.Error);

        var balanceResult = WalletBalance.Add(amount);
        if (balanceResult.IsFailure)
            return Result.Failure(balanceResult.Error);

        WalletBalance = balanceResult.Value;
        _walletTransactions.Add(transaction.Value);
        Version++;
        AddDomainEvent(new RiderFundsAddedDomainEvent(Id, amount, WalletBalance, timestamp));
        return Result.Success();
    }

    public Result DeductFunds(Money amount, DateTimeOffset timestamp)
    {
        ArgumentNullException.ThrowIfNull(amount);

        if (amount.Amount <= 0m)
            return Result.Failure("Amount must be greater than zero.");

        if (WalletBalance.Amount < amount.Amount)
            return Result.Failure("Insufficient funds in the wallet.");

        var transaction = WalletTransaction.Create(Id, WalletTransactionType.Debit, amount, timestamp);
        if (transaction.IsFailure)
            return Result.Failure(transaction.Error);

        var balanceResult = WalletBalance.Subtract(amount);
        if (balanceResult.IsFailure)
            return Result.Failure(balanceResult.Error);

        WalletBalance = balanceResult.Value;
        _walletTransactions.Add(transaction.Value);
        Version++;
        AddDomainEvent(new RiderFundsDeductedDomainEvent(Id, amount, WalletBalance, timestamp));
        return Result.Success();
    }

    public Result AddPaymentMethod(PaymentMethod paymentMethod, DateTimeOffset timestamp)
    {
        if (paymentMethod is null)
            throw new ArgumentNullException(nameof(paymentMethod));

        if (_paymentMethods.Any(x => string.Equals(x.Token, paymentMethod.Token, StringComparison.Ordinal)))
            return Result.Failure("This payment method already exists.");

        if (_paymentMethods.Count == 0)
            paymentMethod.SetAsDefault(true, timestamp);

        _paymentMethods.Add(paymentMethod);
        Version++;
        AddDomainEvent(new RiderPaymentMethodAddedDomainEvent(Id, paymentMethod.Id, timestamp));
        return Result.Success();
    }

    public Result SetDefaultPaymentMethod(Guid paymentMethodId, DateTimeOffset timestamp)
    {
        var paymentMethod = _paymentMethods.FirstOrDefault(x => x.Id == paymentMethodId);
        if (paymentMethod is null)
            return Result.Failure("Payment method not found.");

        if (paymentMethod.IsDefault)
            return Result.Success();

        foreach (var method in _paymentMethods)
            method.SetAsDefault(method == paymentMethod, timestamp);

        Version++;
        AddDomainEvent(new RiderDefaultPaymentMethodChangedDomainEvent(Id, paymentMethod.Id, timestamp));
        return Result.Success();
    }

    public void RegisterRideRequest() => Version++;

    public PaymentMethod? GetDefaultPaymentMethod() =>
        _paymentMethods.FirstOrDefault(x => x.IsDefault);

    public double AverageRating
    {
        get
        {
            if (TotalRatedTrips == 0) return 5.0;
            return (double)TotalRatingScore / TotalRatedTrips;
        }
    }

    public Result RecordRating(RideRating rating, DateTimeOffset timestamp)
    {
        ArgumentNullException.ThrowIfNull(rating);

        if (rating.RatedUserId != Id)
            return Result.Failure("The rating is not addressed to this rider.");

        TotalRatingScore += rating.Stars;
        TotalRatedTrips += 1;
        Version++;
        AddDomainEvent(new RiderRatingRecordedDomainEvent(Id, rating.RideId, rating.Stars, timestamp));
        return Result.Success();
    }
}