using CrystalC2.Tasks.Services;
using Server.Core;
using Server.Tasks.Events;

namespace Server.Tasks.Entities;

public sealed class TaskEntity : EntityBase
{
    public uint BeaconId { get; private init; }
    public uint Command { get; private init; }
    public byte[]? Data { get; private set; }
    public byte[]? Output { get; private set; }
    public DateTimeOffset? TaskedAt { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }

    public static TaskEntity Create(uint beaconId, uint command, byte[]? data)
    {
        var task = new TaskEntity
        {
            BeaconId = beaconId,
            Command = command,
            Data = data,
        };
        
        task.RegisterDomainEvent(new TaskDomainEvent(TaskEventType.TaskStatusPending, task));
        return task;
    }

    public void SetTasked(DateTimeOffset time)
    {
        TaskedAt = time;
        RegisterDomainEvent(new TaskDomainEvent(TaskEventType.TaskStatusTasked, this));
    }

    public void Update(byte[]? output)
    {
        if (output is null)
            return;

        if (Output is null)
        {
            Output = output;
        }
        else
        {
            var temp = new byte[Output.Length + output.Length];
            Buffer.BlockCopy(Output, 0, temp, 0, Output.Length);
            Buffer.BlockCopy(output, 0, temp, Output.Length, output.Length);
            Output = temp;
        }
        
        RegisterDomainEvent(new TaskDomainEvent(TaskEventType.TaskStatusOutput, this));
    }

    public void SetCompleted()
    {
        CompletedAt = DateTimeOffset.UtcNow;
        RegisterDomainEvent(new TaskDomainEvent(TaskEventType.TaskStatusComplete, this));
    }
}
