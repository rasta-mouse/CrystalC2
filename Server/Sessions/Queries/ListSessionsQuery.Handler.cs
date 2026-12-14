using Mediator;
using Server.Core;
using Server.Sessions.Entities;

namespace Server.Sessions.Queries;

public sealed class ListSessionsQueryHandler(
    IRepository<SessionEntity> repository)
    : IQueryHandler<ListSessionsQuery, List<SessionEntity>>
{
    public async ValueTask<List<SessionEntity>> Handle(
        ListSessionsQuery query,
        CancellationToken ct)
    {
        return await repository.ListAsync(ct);
    }
}
