using System.Buffers.Binary;
using Mediator;
using Server.Core;
using Server.Tasks.Entities;
using Server.Tasks.Specifications;

namespace Server.Tasks.Commands;

public sealed class GetPendingTasksCommandHandler(
    IRepository<TaskEntity> repository)
    : ICommandHandler<GetPendingTasksCommand, byte[]>
{
    public async ValueTask<byte[]> Handle(
        GetPendingTasksCommand cmd,
        CancellationToken ct)
    {
        var spec = new ListPendingTasksSpec(cmd.SessionId);
        var tasks = await repository.ListAsync(spec, ct);

        if (tasks.Count == 0)
            // basically an empty task
            return new byte[8];
        
        // mark each one as tasked
        var timestamp = DateTimeOffset.UtcNow;
        tasks.ForEach(t => t.SetTasked(timestamp));

        await repository.UpdateRangeAsync(tasks, ct);
        
        // TLV_TYPE_TASK
        // total length of task data (incl task & cmd id)
        // data
        //  task id
        //  cmd id
        //  task data len
        //  task data
        using var ms = new MemoryStream();

        foreach (var task in tasks)
        {
            var type = new byte[4];
            BinaryPrimitives.WriteUInt32LittleEndian(type, 2); // TLV_TASK
            await ms.WriteAsync(type, ct);
            
            var totalLength = new byte[4];
            BinaryPrimitives.WriteInt32LittleEndian(totalLength, (task.Data?.Length ?? 0) + 12);
            await ms.WriteAsync(totalLength, ct);
            
            var taskId = new byte[4];
            BinaryPrimitives.WriteUInt32LittleEndian(taskId, task.Id);
            await ms.WriteAsync(taskId, ct);

            var cmdId = new byte[4];
            BinaryPrimitives.WriteUInt32LittleEndian(cmdId, task.Command);
            await ms.WriteAsync(cmdId, ct);
            
            var taskLength = new byte[4];
            BinaryPrimitives.WriteInt32LittleEndian(taskLength, task.Data?.Length ?? 0);
            await ms.WriteAsync(taskLength, ct);

            await ms.WriteAsync(task.Data ?? [], ct);
        }
        
        return ms.ToArray();
    }
}
