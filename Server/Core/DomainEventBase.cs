using Mediator;

namespace Server.Core;

public abstract class DomainEventBase : INotification
{
    public DateTimeOffset TimeOccurred { get; } = DateTimeOffset.UtcNow;
}
