using Ardalis.Result;
using Mediator;
using Server.Listeners.Entities;

namespace Server.Listeners.Commands;

public record StartListenerCommand(
    ListenerEntity Listener)
    : ICommand<Result>;
