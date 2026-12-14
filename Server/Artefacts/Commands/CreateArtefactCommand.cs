using Ardalis.Result;
using Mediator;
using Server.Artefacts.Entities;

namespace Server.Artefacts.Commands;

public record CreateArtefactCommand(
    string Name,
    byte[] Bytes,
    string Creator)
    : ICommand<Result<ArtefactEntity>>;
