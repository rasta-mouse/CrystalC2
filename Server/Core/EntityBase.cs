using System.ComponentModel.DataAnnotations.Schema;

namespace Server.Core;

public abstract class EntityBase : IAggregateRoot
{
    public uint Id { get; set; }
    
    private readonly List<DomainEventBase> _domainEvents = [];
    
    [NotMapped]
    public IReadOnlyCollection<DomainEventBase> DomainEvents
        => _domainEvents.AsReadOnly();

    protected void RegisterDomainEvent(DomainEventBase domainEvent)
        => _domainEvents.Add(domainEvent);
    
    public void ClearDomainEvents()
        => _domainEvents.Clear();
}
