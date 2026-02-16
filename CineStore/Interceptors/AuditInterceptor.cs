using System.Text.Json;
using CineStore.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace CineStore.Interceptors;

public class AuditInterceptor : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        CreateAuditLogs(eventData);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        CreateAuditLogs(eventData);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void CreateAuditLogs(DbContextEventData eventData)
    {
        var context = eventData.Context;
        if (context == null) return;

        var auditLogs = new List<AuditLog>();

        foreach (var entry in context.ChangeTracker.Entries())
        {
            if (entry.State == EntityState.Added ||
                entry.State == EntityState.Modified ||
                entry.State == EntityState.Deleted)
            {
                var log = new AuditLog
                {
                    TableName = entry.Metadata.GetTableName() ?? "Unknown",
                    Action = entry.State.ToString(),
                    EntityKey = GetPrimaryKey(entry),
                    Changes = GetChanges(entry)
                };

                auditLogs.Add(log);
            }
        }

        if (auditLogs.Any())
            context.Set<AuditLog>().AddRange(auditLogs);
    }

    private string GetPrimaryKey(EntityEntry entry)
    {
        var key = entry.Properties
            .FirstOrDefault(p => p.Metadata.IsPrimaryKey());

        return key?.CurrentValue?.ToString() ?? "NoKey";
    }

    private string? GetChanges(EntityEntry entry)
    {
        if (entry.State == EntityState.Added)
        {
            return JsonSerializer.Serialize(
                entry.Properties.ToDictionary(p => p.Metadata.Name, p => p.CurrentValue)
            );
        }

        if (entry.State == EntityState.Modified)
        {
            var modified = entry.Properties
                .Where(p => p.IsModified)
                .ToDictionary(
                    p => p.Metadata.Name,
                    p => new
                    {
                        Old = p.OriginalValue,
                        New = p.CurrentValue
                    });

            return JsonSerializer.Serialize(modified);
        }

        if (entry.State == EntityState.Deleted)
        {
            return JsonSerializer.Serialize(
                entry.Properties.ToDictionary(p => p.Metadata.Name, p => p.OriginalValue)
            );
        }

        return null;
    }
}
