using Mediator;
using Server.Core;

namespace Server.Tasks.Events;

public sealed class TaskDomainEventHandler(
    IBroker<TaskDomainEvent> broker)
    : INotificationHandler<TaskDomainEvent>
{
    public ValueTask Handle(
        TaskDomainEvent ev,
        CancellationToken ct)
    {
        broker.Publish(ev);
        return default;
    }
}
