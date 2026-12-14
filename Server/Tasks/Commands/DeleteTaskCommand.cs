using Ardalis.Result;
using Mediator;

namespace Server.Tasks.Commands;

public record DeleteTaskCommand(
    uint Id)
    : ICommand<Result>;
