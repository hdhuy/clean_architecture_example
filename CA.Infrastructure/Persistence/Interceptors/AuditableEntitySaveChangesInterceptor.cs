using CA.Application.Abstractions.Authentication;
using CA.Application.Abstractions.Common;
using CA.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace CA.Infrastructure.Persistence.Interceptors;

public sealed class AuditableEntitySaveChangesInterceptor : SaveChangesInterceptor
{
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly ICurrentUser _currentUser;

    public AuditableEntitySaveChangesInterceptor(IDateTimeProvider dateTimeProvider, ICurrentUser currentUser)
    {
        _dateTimeProvider = dateTimeProvider;
        _currentUser = currentUser;
    }

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        UpdateAuditableEntities(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        UpdateAuditableEntities(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void UpdateAuditableEntities(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        foreach (var entry in context.ChangeTracker.Entries().Where(entry => entry.Entity.GetType().IsAssignableToGenericType(typeof(AuditableEntity<>))))
        {
            dynamic entity = entry.Entity;

            if (entry.State == EntityState.Added)
            {
                entity.CreatedAtUtc = _dateTimeProvider.UtcNow;
                entity.CreatedBy = _currentUser.AccountId?.Value.ToString();
            }

            if (entry.State is EntityState.Added or EntityState.Modified)
            {
                entity.LastModifiedAtUtc = _dateTimeProvider.UtcNow;
                entity.LastModifiedBy = _currentUser.AccountId?.Value.ToString();
            }
        }
    }
}

internal static class TypeExtensions
{
    public static bool IsAssignableToGenericType(this Type givenType, Type genericType)
    {
        return givenType.GetInterfaces().Any(interfaceType => interfaceType.IsGenericType && interfaceType.GetGenericTypeDefinition() == genericType)
            || givenType.BaseType is not null && (givenType.BaseType.IsGenericType && givenType.BaseType.GetGenericTypeDefinition() == genericType
            || givenType.BaseType.IsAssignableToGenericType(genericType));
    }
}
