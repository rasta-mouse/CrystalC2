using Ardalis.Specification;
using Server.Listeners.Entities;

namespace Server.Listeners.Specifications;

public sealed class GetListenerByIdSpec
    : Specification<ListenerEntity>, ISingleResultSpecification<ListenerEntity>
{
    public GetListenerByIdSpec(uint id)
    {
        Query.Where(l => l.Id == id);
    }
}
