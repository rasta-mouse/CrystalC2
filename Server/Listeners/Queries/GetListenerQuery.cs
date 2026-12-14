using Ardalis.Result;
using Mediator;
using Server.Listeners.Entities;

namespace Server.Listeners.Queries;

public record GetListenerQuery(
    uint Id)
    : IQuery<Result<ListenerEntity>>;
