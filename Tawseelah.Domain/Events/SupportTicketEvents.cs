using System;
using Tawseelah.Domain.Enums;

namespace Tawseelah.Domain.Events;

public record SupportTicketCreatedDomainEvent(
    Guid TicketId,
    Guid RideId,
    Guid RaisedBy,
    TicketPriority Priority,
    DateTimeOffset OccurredOn) : IDomainEvent;

public record SupportTicketResolvedDomainEvent(
    Guid TicketId,
    DateTimeOffset OccurredOn) : IDomainEvent;

public record SupportTicketProgressStartedDomainEvent(
    Guid TicketId,
    DateTimeOffset OccurredOn) : IDomainEvent;

public record SupportTicketClosedDomainEvent(
    Guid TicketId,
    DateTimeOffset OccurredOn) : IDomainEvent;

public record SupportTicketEscalatedDomainEvent(
    Guid TicketId,
    TicketPriority NewPriority,
    DateTimeOffset OccurredOn) : IDomainEvent;
