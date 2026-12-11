namespace Tawseelah.Application.Features.Rider.Queries.DTOs;

public sealed record RiderWalletOverviewResponse(
    Guid RiderId,
    decimal Balance,
    string Currency,
    IReadOnlyList<RiderPaymentMethodResponse> PaymentMethods,
    IReadOnlyList<WalletTransactionResponse> RecentTransactions);

public sealed record RiderPaymentMethodResponse(
    Guid PaymentMethodId,
    string Last4Digits,
    bool IsDefault);

public sealed record WalletTransactionResponse(
    Guid TransactionId,
    string Type,
    decimal Amount,
    string Currency,
    DateTimeOffset CreatedAt);
