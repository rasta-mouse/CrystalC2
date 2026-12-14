using Ardalis.Specification;
using Server.Sessions.Entities;

namespace Server.Sessions.Specifications;

public sealed class GetSessionsByStatusSpec : Specification<SessionEntity>
{
    public GetSessionsByStatusSpec(SessionStatus status)
    {
        Query.Where(s => s.Status == status);
    }
}
