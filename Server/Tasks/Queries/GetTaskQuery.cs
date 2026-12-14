using Ardalis.Result;
using Mediator;
using Server.Tasks.Entities;

namespace Server.Tasks.Queries;

public record GetTaskQuery(
    uint Id)
    : IQuery<Result<TaskEntity>>;
