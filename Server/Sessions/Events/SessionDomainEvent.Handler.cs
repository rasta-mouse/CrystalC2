using Mediator;
using Server.Core;

namespace Server.Sessions.Events;

public sealed class SessionDomainEventHandler(
    IBroker<SessionDomainEvent> broker)
    : INotificationHandler<SessionDomainEvent>
{
    public ValueTask Handle(
        SessionDomainEvent ev,
        CancellationToken ct)
    {
        broker.Publish(ev);
        return default;
    }
}
