using Microsoft.EntityFrameworkCore.Diagnostics;
using Server.Core;

namespace Server.Infrastructure;

public sealed class EventDispatchInterceptor(
    DomainEventDispatcher domainEventDispatcher)
    : SaveChangesInterceptor
{
    public override async ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData,
        int result,
        CancellationToken ct = new())
    {
        if (eventData.Context is AppDbContext ctx)
        {
            var entities = ctx.ChangeTracker.Entries<EntityBase>()
                .Select(e => e.Entity)
                .Where(e => e.DomainEvents.Count > 0);

            await domainEventDispatcher.DispatchAndClearEvents(entities);
        }
        
        return await base.SavedChangesAsync(eventData, result, ct);
    }
}
