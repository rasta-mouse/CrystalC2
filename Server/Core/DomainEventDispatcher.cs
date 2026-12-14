using Mediator;

namespace Server.Core;

public sealed class DomainEventDispatcher(IMediator mediator)
{
    public async Task DispatchAndClearEvents(IEnumerable<EntityBase> entities)
    {
        foreach (var entity in entities)
        {
            var domainEvents = entity.DomainEvents.ToArray();
            entity.ClearDomainEvents();

            foreach (var domainEvent in domainEvents)
            {
                await mediator.Publish(domainEvent);
            }
        }
    }
}
