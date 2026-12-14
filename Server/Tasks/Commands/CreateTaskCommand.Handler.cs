using Ardalis.Result;
using Mediator;
using Server.Core;
using Server.Tasks.Entities;

namespace Server.Tasks.Commands;

public sealed class CreateTaskCommandHandler(
    IRepository<TaskEntity> repository)
    : ICommandHandler<CreateTaskCommand, Result<TaskEntity>>
{
    public async ValueTask<Result<TaskEntity>> Handle(
        CreateTaskCommand cmd,
        CancellationToken ct)
    {
        var task = TaskEntity.Create(
            cmd.BeaconId,
            cmd.Command,
            cmd.Data);

        task = await repository.AddAsync(task, ct);

        return Result.Success(task);
    }
}
