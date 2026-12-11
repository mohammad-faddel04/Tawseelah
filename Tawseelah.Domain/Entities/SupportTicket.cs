using Tawseelah.Domain.Enums;
using Tawseelah.Domain.Events;
using Tawseelah.Domain.Shared;

namespace Tawseelah.Domain.Entities;

public sealed class SupportTicket : AggregateRoot
{
    public Guid Id { get; private set; }
    public Guid RideId { get; private set; }
    public Guid RaisedBy { get; private set; }
    public string IssueText { get; private set; } = null!;
    public string? AdminResponse { get; private set; }
    public TicketStatus Status { get; private set; }
    public TicketPriority Priority { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? ResolvedAt { get; private set; }
    public DateTimeOffset? ClosedAt { get; private set; }

    private SupportTicket()
    {
    }

    private SupportTicket(
        Guid rideId,
        Guid raisedBy,
        string issueText,
        DateTimeOffset createdAt,
        TicketPriority priority = TicketPriority.Medium)
    {
        Id = Guid.NewGuid();
        RideId = rideId;
        RaisedBy = raisedBy;
        IssueText = issueText;
        Priority = priority;
        Status = TicketStatus.Open;
        CreatedAt = createdAt;
    }
    
    public static Result<SupportTicket> Create(
        Guid rideId,
        Guid raisedBy,
        string issueText,
        DateTimeOffset createdAt,
        TicketPriority priority = TicketPriority.Medium) =>//because i used => i cant do the add domain
        //with var ticket= etc to the ticket.AddDomainEvent beause => must work with single expresion can do multible
        rideId == Guid.Empty
            ? Result.Failure<SupportTicket>("Ride ID cannot be empty.")
            : raisedBy == Guid.Empty
                ? Result.Failure<SupportTicket>("Raised-by ID cannot be empty.")
                : string.IsNullOrWhiteSpace(issueText)
                    ? Result.Failure<SupportTicket>("Issue text cannot be empty.")
                    : !Enum.IsDefined(priority)
                        ? Result.Failure<SupportTicket>("Ticket priority is invalid.")
                        : CreateAndRaiseEvent(rideId, raisedBy, issueText, createdAt, priority);

    private static Result<SupportTicket> CreateAndRaiseEvent(
        Guid rideId,
        Guid raisedBy,
        string issueText,
        DateTimeOffset createdAt,
        TicketPriority priority)
    {
        var ticket = new SupportTicket(rideId, raisedBy, issueText, createdAt, priority);
        ticket.AddDomainEvent(new SupportTicketCreatedDomainEvent(
            ticket.Id, ticket.RideId, ticket.RaisedBy, ticket.Priority, createdAt));
        return Result.Success(ticket);
    }

    public Result Resolve(string response, DateTimeOffset resolvedAt)
    {
        if (string.IsNullOrWhiteSpace(response))
            return Result.Failure("Admin response cannot be empty.");

        if (Status is TicketStatus.Resolved or TicketStatus.Closed)
            return Result.Failure("Only an open or in-progress ticket can be resolved.");

        AdminResponse = response;
        Status = TicketStatus.Resolved;
        ResolvedAt = resolvedAt;
        AddDomainEvent(new SupportTicketResolvedDomainEvent(Id, resolvedAt));
        return Result.Success();
    }

    public Result StartProgress(DateTimeOffset startedAt)
    {
        if (Status != TicketStatus.Open)
            return Result.Failure("Only an open ticket can be moved into progress.");

        Status = TicketStatus.InProgress;
        AddDomainEvent(new SupportTicketProgressStartedDomainEvent(Id, startedAt));
        return Result.Success();
    }

    public Result Close(DateTimeOffset closedAt)
    {
        if (Status != TicketStatus.Resolved)
            return Result.Failure("Only a resolved ticket can be closed.");

        Status = TicketStatus.Closed;
        ClosedAt = closedAt;
        AddDomainEvent(new SupportTicketClosedDomainEvent(Id, closedAt));
        return Result.Success();
    }

    public Result Escalate(TicketPriority newPriority, DateTimeOffset escalatedAt)
    {
        if (!Enum.IsDefined(newPriority))
            return Result.Failure("Ticket priority is invalid.");

        if (Status == TicketStatus.Closed)
            return Result.Failure("A closed ticket cannot be escalated.");

        Priority = newPriority;
        AddDomainEvent(new SupportTicketEscalatedDomainEvent(Id, newPriority, escalatedAt));
        return Result.Success();
    }
}