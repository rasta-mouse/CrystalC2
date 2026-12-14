using CrystalC2.Artefacts.Services;
using Server.Artefacts.Entities;
using Server.Core;

namespace Server.Artefacts.Events;

public sealed class ArtefactDomainEvent(
    ArtefactEventType type,
    ArtefactEntity artefact) : DomainEventBase
{
    public ArtefactEventType Type { get; } = type;
    public ArtefactEntity Artefact { get; } = artefact;
}
