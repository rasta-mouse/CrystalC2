using CrystalC2.Listeners.Services;
using Server.Core;
using Server.Listeners.Entities;

namespace Server.Listeners.Events;

public sealed class ListenerDomainEvent(
    ListenerEventType type,
    ListenerEntity listener)
    : DomainEventBase
{
    public ListenerEventType Type { get; } = type;
    public ListenerEntity Listener { get; } = listener;
}
