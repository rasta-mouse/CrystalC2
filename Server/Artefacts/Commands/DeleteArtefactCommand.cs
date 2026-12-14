using Ardalis.Result;
using Mediator;

namespace Server.Artefacts.Commands;

public record DeleteArtefactCommand(
    uint Id)
    : ICommand<Result>;
