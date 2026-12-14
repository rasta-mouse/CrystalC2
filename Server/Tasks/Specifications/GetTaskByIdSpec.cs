using Ardalis.Specification;
using Server.Tasks.Entities;

namespace Server.Tasks.Specifications;

public sealed class GetTaskByIdSpec : Specification<TaskEntity>, ISingleResultSpecification<TaskEntity>
{
    public GetTaskByIdSpec(uint id)
    {
        Query.Where(t => t.Id == id);
    }
}
