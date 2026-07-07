using CA.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;

namespace CA.Infrastructure.Persistence.Interceptors;

public sealed class DomainEventSaveChangesInterceptor : SaveChangesInterceptor
{
    private readonly ILogger<DomainEventSaveChangesInterceptor> _logger;

    public DomainEventSaveChangesInterceptor(ILogger<DomainEventSaveChangesInterceptor> logger)
    {
        _logger = logger;
    }

    public override async ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData,
        int result,
        CancellationToken cancellationToken = default)
    {
        PublishDomainEvents(eventData.Context);
        return await base.SavedChangesAsync(eventData, result, cancellationToken).ConfigureAwait(false);
    }

    private void PublishDomainEvents(DbContext? context)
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
            foreach (var domainEvent in entity.DomainEvents)
            {
                _logger.LogInformation("Domain event raised: {DomainEvent}", domainEvent.GetType().Name);
            }

            entity.ClearDomainEvents();
        }
    }
}
