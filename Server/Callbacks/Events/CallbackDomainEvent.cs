using Server.Core;

namespace Server.Callbacks.Events;

public abstract class CallbackDomainEvent : DomainEventBase
{
    public abstract CallbackType Type { get; }
    public abstract object Data { get; }
}

public enum CallbackType
{
    Metadata = 1,
    Output = 2,
    Exit = 3
}
