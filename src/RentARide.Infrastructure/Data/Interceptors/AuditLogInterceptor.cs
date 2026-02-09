using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using RentARide.Domain.Common;
using RentARide.Domain.Entities;

namespace RentARide.Infrastructure.Data.Interceptors;

public class AuditLogInterceptor : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        if (eventData.Context is null) return result;
        ApplySoftDelete(eventData.Context);
        SetAuditTimestamps(eventData.Context);
        AddAuditLogs(eventData.Context);
        return result;
    }

    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        if (eventData.Context is null) return result;
        ApplySoftDelete(eventData.Context);
        SetAuditTimestamps(eventData.Context);
        AddAuditLogs(eventData.Context);
        return await ValueTask.FromResult(result);
    }

    private static void SetAuditTimestamps(DbContext context)
    {
        var now = DateTime.UtcNow;
        foreach (var entry in context.ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                entry.Entity.UpdatedAt = null;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
            }
        }
    }

    private static void ApplySoftDelete(DbContext context)
    {
        var softDeletableEntries = context.ChangeTracker.Entries()
            .Where(e => e.Entity is ISoftDeletable && e.State == EntityState.Deleted);

        var now = DateTime.UtcNow;
        foreach (var entry in softDeletableEntries)
        {
            entry.State = EntityState.Modified;
            var entity = (ISoftDeletable)entry.Entity;
            entity.IsDeleted = true;
            entity.DeletedAt = now;
            if (entity is BaseEntity baseEntity)
                baseEntity.UpdatedAt = now;
        }
    }

    private static void AddAuditLogs(DbContext context)
    {
        var auditableEntries = context.ChangeTracker.Entries()
            .Where(e => e.Entity is IAuditable && e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .ToList();

        foreach (var entry in auditableEntries)
        {
            var entityName = entry.Entity.GetType().Name;
            var idProp = entry.Property("Id");
            var entityId = (entry.State == EntityState.Deleted ? idProp.OriginalValue : idProp.CurrentValue)?.ToString() ?? string.Empty;
            var action = entry.State.ToString();
            string? oldValues = null;
            string? newValues = null;

            if (entry.State == EntityState.Modified)
            {
                var modifiedProps = entry.Properties.Where(p => p.IsModified).ToList();
                var oldDict = modifiedProps.ToDictionary(p => p.Metadata.Name, p => p.OriginalValue);
                var newDict = modifiedProps.ToDictionary(p => p.Metadata.Name, p => p.CurrentValue);
                oldValues = JsonSerializer.Serialize(oldDict);
                newValues = JsonSerializer.Serialize(newDict);
            }
            else if (entry.State == EntityState.Added)
            {
                newValues = JsonSerializer.Serialize(entry.Properties.ToDictionary(p => p.Metadata.Name, p => p.CurrentValue));
            }
            else if (entry.State == EntityState.Deleted)
            {
                oldValues = JsonSerializer.Serialize(entry.Properties.ToDictionary(p => p.Metadata.Name, p => p.OriginalValue));
            }

            context.Set<AuditLog>().Add(new AuditLog
            {
                Id = Guid.NewGuid(),
                EntityName = entityName,
                EntityId = entityId,
                Action = action,
                OldValues = oldValues,
                NewValues = newValues,
                ChangedAt = DateTime.UtcNow
            });
        }
    }
}
