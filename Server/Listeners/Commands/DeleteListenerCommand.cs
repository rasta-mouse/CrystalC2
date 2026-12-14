using Ardalis.Result;
using Mediator;

namespace Server.Listeners.Commands;

public record DeleteListenerCommand(
    uint Id)
    : ICommand<Result>;
