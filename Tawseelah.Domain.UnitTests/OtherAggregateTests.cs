using Tawseelah.Domain.Entities;
using Tawseelah.Domain.Enums;
using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Domain.UnitTests;

public sealed class OtherAggregateTests
{
    [Fact]
    public void Subscription_renewal_extends_expiry_and_rejects_invalid_duration()
    {
        var subscription = Subscription.Create(
            DomainTestData.RiderId,
            10,
            DomainTestData.Start.AddDays(30),
            DomainTestData.Start).Value;

        Assert.True(subscription.Renew(0, DomainTestData.Start).IsFailure);
        Assert.True(subscription.Renew(7, DomainTestData.Start.AddDays(2)).IsSuccess);
        Assert.Equal(DomainTestData.Start.AddDays(37), subscription.ExpiryDate);
    }

    [Fact]
    public void Support_ticket_requires_resolve_before_close_and_preserves_transition_events()
    {
        var ticket = SupportTicket.Create(
            Guid.NewGuid(),
            DomainTestData.RiderId,
            "Trip charge was incorrect.",
            DomainTestData.Start,
            TicketPriority.High).Value;

        Assert.True(ticket.Close(DomainTestData.Start.AddMinutes(1)).IsFailure);
        Assert.True(ticket.StartProgress(DomainTestData.Start.AddMinutes(1)).IsSuccess);
        Assert.True(ticket.Resolve("Refund reviewed.", DomainTestData.Start.AddMinutes(2)).IsSuccess);
        Assert.True(ticket.Close(DomainTestData.Start.AddMinutes(3)).IsSuccess);
        Assert.True(ticket.Escalate(TicketPriority.Critical, DomainTestData.Start.AddMinutes(4)).IsFailure);
        Assert.Equal(TicketStatus.Closed, ticket.Status);
        Assert.Equal(4, ticket.DomainEvents.Count);
    }
}
