using Ardalis.Specification;
using Server.Artefacts.Entities;

namespace Server.Artefacts.Specifications;

public sealed class GetArtefactByIdSpec : Specification<ArtefactEntity>, ISingleResultSpecification<ArtefactEntity>
{
    public GetArtefactByIdSpec(uint id)
    {
        Query.Where(p => p.Id == id);
    }
}
