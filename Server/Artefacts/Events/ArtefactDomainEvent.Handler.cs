using Mediator;
using Server.Core;

namespace Server.Artefacts.Events;

public sealed class ArtefactDomainEventHandler(
    IBroker<ArtefactDomainEvent> broker)
    : INotificationHandler<ArtefactDomainEvent>
{
    public ValueTask Handle(
        ArtefactDomainEvent ev,
        CancellationToken ct)
    {
        broker.Publish(ev);
        return default;
    }
}
