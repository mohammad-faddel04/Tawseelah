using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Entities;
using Tawseelah.Domain.Events;

namespace Tawseelah.Infrastructure.Persistence.Interceptors;

internal sealed class PublishDomainEventsInterceptor : SaveChangesInterceptor
{
    private readonly IPublisher _publisher;

    public PublishDomainEventsInterceptor(IPublisher publisher)
    {
        _publisher = publisher;
    }

    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        if (eventData.Context is { } context &&
            context.ChangeTracker.Entries<AggregateRoot>()
                .Any(entry => entry.Entity.DomainEvents.Count > 0))
        {
            throw new InvalidOperationException(
                "Use SaveChangesAsync when aggregate roots have pending domain events.");
        }

        return base.SavingChanges(eventData, result);
    }

    public override async ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData,
        int result,
        CancellationToken cancellationToken = default)
    {
        var savedResult = await base.SavedChangesAsync(eventData, result, cancellationToken);
        if (eventData.Context is not { } context)
        {
            return savedResult;
        }

        var pendingEvents = context.ChangeTracker
            .Entries<AggregateRoot>()
            .Select(entry => (
                Aggregate: entry.Entity,
                Events: entry.Entity.DomainEvents.ToArray()))
            .Where(item => item.Events.Length > 0)
            .ToArray();
        //i clear before publishing to prevent duplicate dispatch on faluire
        foreach (var item in pendingEvents)
        {
            item.Aggregate.ClearDomainEvents(item.Events);
        }
    

        foreach (var item in pendingEvents)
        {
            foreach (var domainEvent in item.Events)
            {
                var notificationType = typeof(DomainEventNotification<>)
                    .MakeGenericType(domainEvent.GetType());
                var notification = Activator.CreateInstance(notificationType, domainEvent)
                    ?? throw new InvalidOperationException(
                        $"Failed to create a notification for {domainEvent.GetType().FullName}.");

                if (notification is not INotification mediatrNotification)
                {
                    throw new InvalidOperationException(
                        $"Notification type {notificationType.FullName} does not implement INotification.");
                }

                await _publisher.Publish(mediatrNotification, cancellationToken);
            }
        }

        

        return savedResult;
    }
}
