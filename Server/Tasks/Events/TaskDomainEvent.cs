using CrystalC2.Tasks.Services;
using Server.Core;
using Server.Tasks.Entities;

namespace Server.Tasks.Events;

public sealed class TaskDomainEvent(TaskEventType type, TaskEntity task) : DomainEventBase
{
    public TaskEventType Type { get; } = type;
    public TaskEntity Entity { get; } = task;
}
