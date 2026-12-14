using CrystalC2.Sessions.Services;
using Server.Core;
using Server.Sessions.Entities;

namespace Server.Sessions.Events;

public sealed class SessionDomainEvent(
    SessionEventType type,
    SessionEntity session)
    : DomainEventBase
{
    public SessionEventType Type { get; } = type;
    public SessionEntity Session { get; } = session;
}
