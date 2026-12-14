using Ardalis.Result;
using CrystalC2.Artefacts.Services;
using Mediator;
using Server.Artefacts.Entities;
using Server.Artefacts.Events;
using Server.Artefacts.Specifications;
using Server.Core;

namespace Server.Artefacts.Commands;

public sealed class DeleteArtefactCommandHandler(
    IRepository<ArtefactEntity> repository,
    IBroker<ArtefactDomainEvent> broker)
    : ICommandHandler<DeleteArtefactCommand, Result>
{
    public async ValueTask<Result> Handle(
        DeleteArtefactCommand cmd,
        CancellationToken ct)
    {
        var spec = new GetArtefactByIdSpec(cmd.Id);
        var artefact = await repository.FirstOrDefaultAsync(spec, ct);

        if (artefact is null)
            return Result.NotFound();
        
        await repository.DeleteAsync(artefact, ct);
        broker.Publish(new ArtefactDomainEvent(ArtefactEventType.ArtefactEventDeleted, artefact));
        
        return Result.Success();
    }
}
