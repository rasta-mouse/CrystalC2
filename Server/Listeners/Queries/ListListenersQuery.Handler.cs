using Mediator;
using Server.Core;
using Server.Listeners.Entities;

namespace Server.Listeners.Queries;

public sealed class ListListenersQueryHandler(
    IReadRepository<ListenerEntity> repository)
    : IQueryHandler<ListListenersQuery, List<ListenerEntity>>
{
    public async ValueTask<List<ListenerEntity>> Handle(
        ListListenersQuery query,
        CancellationToken ct)
    {
        return await repository.ListAsync(ct);
    }
}
