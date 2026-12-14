using Mediator;
using Server.Artefacts.Entities;

namespace Server.Artefacts.Queries;

public record ListArtefactsQuery
    : IQuery<List<ArtefactEntity>>;
