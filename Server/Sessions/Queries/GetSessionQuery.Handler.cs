using Ardalis.Result;
using Mediator;
using Server.Core;
using Server.Sessions.Entities;
using Server.Sessions.Specifications;

namespace Server.Sessions.Queries;

public sealed class GetSessionQueryHandler(
    IReadRepository<SessionEntity> repository)
    : IQueryHandler<GetSessionQuery, Result<SessionEntity>>
{
    public async ValueTask<Result<SessionEntity>> Handle(
        GetSessionQuery query,
        CancellationToken ct)
    {
        var spec = new GetSessionByIdSpec(query.Id);
        var session = await repository.FirstOrDefaultAsync(spec, ct);

        return session is null
            ? Result.NotFound()
            : Result.Success(session);
    }
}
