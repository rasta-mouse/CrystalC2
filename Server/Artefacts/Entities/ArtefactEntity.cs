using CrystalC2.Artefacts.Services;
using Server.Artefacts.Events;
using Server.Core;

namespace Server.Artefacts.Entities;

public sealed class ArtefactEntity : EntityBase
{
    public string Name { get; init; }
    public byte[] Bytes { get; init; }
    public string Creator { get; init; }
    public DateTimeOffset DateCreated { get; init; } 

    public static ArtefactEntity Create(string name, byte[] bytes, string creator)
    {
        var artefact = new ArtefactEntity
        {
            Name = name,
            Bytes = bytes,
            Creator = creator,
            DateCreated = DateTimeOffset.UtcNow
        };
        
        artefact.RegisterDomainEvent(new ArtefactDomainEvent(ArtefactEventType.ArtefactEventCreated, artefact));
        return artefact;
    }
}
