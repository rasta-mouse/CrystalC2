using Ardalis.Result;
using Mediator;
using Server.Artefacts.Entities;
using Server.Core;

namespace Server.Artefacts.Commands;

public sealed class CreateArtefactCommandHandler(
    IRepository<ArtefactEntity> repository)
    : ICommandHandler<CreateArtefactCommand, Result<ArtefactEntity>>
{
    public async ValueTask<Result<ArtefactEntity>> Handle(
        CreateArtefactCommand cmd,
        CancellationToken ct)
    {
        var artefact = ArtefactEntity.Create(
            cmd.Name,
            cmd.Bytes,
            cmd.Creator);

        artefact = await repository.AddAsync(artefact, ct);

        return Result.Success(artefact);
    }
}
