using Ardalis.Result;
using CrystalC2.Tasks.Services;
using Mediator;
using Server.Core;
using Server.Tasks.Entities;
using Server.Tasks.Events;
using Server.Tasks.Specifications;

namespace Server.Tasks.Commands;

public sealed class DeleteTaskCommandHandler(
    IRepository<TaskEntity> repository,
    IMediator mediator):
    ICommandHandler<DeleteTaskCommand, Result>
{
    public async ValueTask<Result> Handle(
        DeleteTaskCommand cmd,
        CancellationToken ct)
    {
        var spec = new GetTaskByIdSpec(cmd.Id);
        var task = await repository.FirstOrDefaultAsync(spec, ct);

        if (task is null)
            return Result.NotFound();
        
        // don't delete a task if it's already been sent
        if (task.TaskedAt is not null)
            return Result.Error("Task has already been sent");
        
        await repository.DeleteAsync(task, ct);
        await mediator.Publish(new TaskDomainEvent(TaskEventType.TaskStatusCancelled, task), ct);
        
        return Result.Success();
    }
}
