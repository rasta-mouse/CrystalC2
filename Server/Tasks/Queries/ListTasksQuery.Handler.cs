using Mediator;
using Server.Core;
using Server.Tasks.Entities;

namespace Server.Tasks.Queries;

public sealed class ListTasksQueryHandler(
    IReadRepository<TaskEntity> repository)
    : IQueryHandler<ListTasksQuery, List<TaskEntity>>
{
    public async ValueTask<List<TaskEntity>> Handle(
        ListTasksQuery query,
        CancellationToken ct)
    {
        return await repository.ListAsync(ct);
    }
}
