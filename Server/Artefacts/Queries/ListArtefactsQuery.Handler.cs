using Mediator;
using Server.Artefacts.Entities;
using Server.Core;

namespace Server.Artefacts.Queries;

public sealed class ListArtefactsQueryHandler(
    IReadRepository<ArtefactEntity> repository)
    : IQueryHandler<ListArtefactsQuery, List<ArtefactEntity>>
{
    public async ValueTask<List<ArtefactEntity>> Handle(
        ListArtefactsQuery query, 
        CancellationToken ct)
    {
        return await repository.ListAsync(ct);
    }
}
