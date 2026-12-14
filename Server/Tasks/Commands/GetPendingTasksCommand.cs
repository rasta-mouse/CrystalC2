using Mediator;
using Server.Tasks.Entities;

namespace Server.Tasks.Commands;

public record GetPendingTasksCommand(
    uint SessionId)
    : ICommand<byte[]>;
