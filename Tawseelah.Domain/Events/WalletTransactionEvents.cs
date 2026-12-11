using System;
using Tawseelah.Domain.Enums;
using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Domain.Events;

public record WalletTransactionCreatedDomainEvent(
    Guid TransactionId,
    Guid RiderId,
    WalletTransactionType Type,
    Money Amount,
    DateTimeOffset OccurredOn) : IDomainEvent;
