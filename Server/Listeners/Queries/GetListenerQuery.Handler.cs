using Ardalis.Result;
using Mediator;
using Server.Core;
using Server.Listeners.Entities;
using Server.Listeners.Specifications;

namespace Server.Listeners.Queries;

public sealed class GetListenerQueryHandler(
    IReadRepository<ListenerEntity> repository)
    : IQueryHandler<GetListenerQuery, Result<ListenerEntity>>
{
    public async ValueTask<Result<ListenerEntity>> Handle(
        GetListenerQuery query,
        CancellationToken ct)
    {
        var spec = new GetListenerByIdSpec(query.Id);
        var listener = await repository.FirstOrDefaultAsync(spec, ct);

        return listener is null
            ? Result.NotFound()
            : Result.Success(listener);
    }
}
