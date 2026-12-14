using Ardalis.Specification;
using Server.Tasks.Entities;

namespace Server.Tasks.Specifications;

public sealed class ListPendingTasksSpec : Specification<TaskEntity>
{
    public ListPendingTasksSpec(uint sessionId)
    {
        Query.Where(t => t.BeaconId == sessionId && t.TaskedAt == null);
    }
}
