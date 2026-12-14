using Ardalis.Result;
using Mediator;
using Server.Tasks.Entities;

namespace Server.Tasks.Commands;

public record CreateTaskCommand(
    uint BeaconId,
    uint Command,
    byte[]? Data)
    : ICommand<Result<TaskEntity>>;
