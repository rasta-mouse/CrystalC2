using Mediator;
using Server.Tasks.Entities;

namespace Server.Tasks.Queries;

public record ListTasksQuery
    : IQuery<List<TaskEntity>>;
