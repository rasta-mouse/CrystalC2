using Ardalis.Result;
using Mediator;
using Server.Core;
using Server.Tasks.Entities;
using Server.Tasks.Specifications;

namespace Server.Tasks.Queries;

public sealed class GetTaskQueryHandler(
    IReadRepository<TaskEntity> repository)
    : IQueryHandler<GetTaskQuery, Result<TaskEntity>>
{
    public async ValueTask<Result<TaskEntity>> Handle(
        GetTaskQuery query,
        CancellationToken ct)
    {
        var spec = new GetTaskByIdSpec(query.Id);
        var task = await repository.FirstOrDefaultAsync(spec, ct);

        return task is null
            ? Result.NotFound()
            : Result.Success(task);
    }
}
