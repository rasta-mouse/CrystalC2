using Mediator;
using Server.Listeners.Entities;

namespace Server.Listeners.Queries;

public record ListListenersQuery 
    : IQuery<List<ListenerEntity>>;
