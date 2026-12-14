using System.Text;
using CrystalC2.Tasks.Services;
using Google.Protobuf;
using Grpc.Core;
using Mediator;
using Server.Core;
using Server.Tasks.Commands;
using Server.Tasks.Entities;
using Server.Tasks.Events;

namespace Server.Tasks.Services;

public sealed class TaskService(
    IMediator mediator,
    IBroker<TaskDomainEvent> broker)
    : TaskProtoService.TaskProtoServiceBase
{
    public override async Task StreamTask(
        TaskRequest req,
        IServerStreamWriter<TaskEvent> stream,
        ServerCallContext ctx)
    {
        var cmd = new CreateTaskCommand(
            req.BeaconId,
            req.CommandId,
            req.HasTaskData ? req.TaskData.ToByteArray() : null);
        
        // queue the task
        var result = await mediator.Send(cmd, ctx.CancellationToken);

        if (!result.IsSuccess)
        {
            var error = string.Join(", ", result.Errors);
            await stream.WriteAsync(new TaskEvent
            {
                Type = TaskEventType.TaskStatusError,
                Info = new TaskInfo
                {
                    CommandId = req.CommandId,
                    Output = ByteString.CopyFrom(Encoding.UTF8.GetBytes(error))
                }
            });
            
            return;
        }
        
        try
        {
            // subscribe to task updates
            var (reader, subscription) = broker.Subscribe();

            using (subscription)
            {
                await foreach (var ev in reader.ReadAllAsync(ctx.CancellationToken))
                {
                    if (ev.Entity.Id != result.Value.Id)
                        continue;
                    
                    // send the output
                    await stream.WriteAsync(new TaskEvent
                    {
                        Type = ev.Type,
                        Info = ToTaskInfo(ev.Entity)
                    }, ctx.CancellationToken);
                        
                    // are we done?
                    if (ev.Type is TaskEventType.TaskStatusCancelled or TaskEventType.TaskStatusComplete)
                        return;
                }
            }
        }
        catch (OperationCanceledException)
        {
            
        }
    }

    private static TaskInfo ToTaskInfo(TaskEntity task)
    {
        var info = new TaskInfo
        {
            TaskId = task.Id,
            CommandId = task.Command
        };
        
        if (task.Data is not null)
            info.Data = ByteString.CopyFrom(task.Data);
        
        if (task.Output is not null)
            info.Output = ByteString.CopyFrom(task.Output);

        return info;
    }
}
