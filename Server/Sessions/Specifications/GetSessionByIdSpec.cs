using Ardalis.Specification;
using Server.Sessions.Entities;

namespace Server.Sessions.Specifications;

public sealed class GetSessionByIdSpec : Specification<SessionEntity>, ISingleResultSpecification<SessionEntity>
{
    public GetSessionByIdSpec(uint id)
    {
        Query.Where(s => s.Id == id);
    }
}
