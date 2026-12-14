using Ardalis.Result;
using Mediator;

namespace Server.Sessions.Commands;

public record DeleteSessionCommand(
    uint Id)
    : ICommand<Result>;
