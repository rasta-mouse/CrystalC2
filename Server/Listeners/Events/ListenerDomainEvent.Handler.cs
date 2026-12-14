using Mediator;
using Server.Core;

namespace Server.Listeners.Events;

public sealed class ListenerDomainEventHandler(
    IBroker<ListenerDomainEvent> broker)
    : INotificationHandler<ListenerDomainEvent>
{
    public ValueTask Handle(
        ListenerDomainEvent ev,
        CancellationToken ct)
    {
        broker.Publish(ev);
        return default;
    }
}
