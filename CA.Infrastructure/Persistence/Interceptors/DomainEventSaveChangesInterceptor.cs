using CA.Application.Abstractions.Messaging;
using CA.Domain.Common;
using CA.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CA.Infrastructure.Persistence.Interceptors;

public sealed class DomainEventSaveChangesInterceptor : SaveChangesInterceptor
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<DomainEventSaveChangesInterceptor> _logger;

    public DomainEventSaveChangesInterceptor(
        IServiceProvider serviceProvider,
        ILogger<DomainEventSaveChangesInterceptor> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public override async ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData,
        int result,
        CancellationToken cancellationToken = default)
    {
        await PublishDomainEvents(eventData.Context, cancellationToken).ConfigureAwait(false);
        return await base.SavedChangesAsync(eventData, result, cancellationToken).ConfigureAwait(false);
    }

    private async Task PublishDomainEvents(DbContext? context, CancellationToken cancellationToken)
    {
        if (context is null)
        {
            return;
        }

        var entities = context.ChangeTracker
            .Entries<IHasDomainEvents>()
            .Where(entry => entry.Entity.DomainEvents.Count > 0)
            .Select(entry => entry.Entity)
            .ToArray();

        foreach (var entity in entities)
        {
            foreach (var domainEvent in entity.DomainEvents.ToArray())
            {
                _logger.LogInformation("Domain event raised: {DomainEvent}", domainEvent.GetType().Name);
                await PublishDomainEvent(domainEvent, cancellationToken).ConfigureAwait(false);
            }

            entity.ClearDomainEvents();
        }
    }

    private async Task PublishDomainEvent(DomainEvent domainEvent, CancellationToken cancellationToken)
    {
        var handlerType = typeof(IDomainEventHandler<>).MakeGenericType(domainEvent.GetType());
        var handlers = _serviceProvider.GetServices(handlerType);
        var handleMethod = handlerType.GetMethod(nameof(IDomainEventHandler<DomainEvent>.Handle));

        foreach (var handler in handlers)
        {
            if (handleMethod?.Invoke(handler, [domainEvent, cancellationToken]) is Task task)
            {
                await task.ConfigureAwait(false);
            }
        }
    }
}
