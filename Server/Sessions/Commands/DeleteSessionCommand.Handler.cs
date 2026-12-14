using Ardalis.Result;
using CrystalC2.Sessions.Services;
using Mediator;
using Server.Core;
using Server.Sessions.Entities;
using Server.Sessions.Events;
using Server.Sessions.Specifications;

namespace Server.Sessions.Commands;

public sealed class DeleteSessionCommandHandler(
    IRepository<SessionEntity> repo,
    IMediator mediator)
    : ICommandHandler<DeleteSessionCommand, Result>
{
    public async ValueTask<Result> Handle(
        DeleteSessionCommand cmd,
        CancellationToken ct)
    {
        var spec = new GetSessionByIdSpec(cmd.Id);
        var session = await repo.SingleOrDefaultAsync(spec, ct);

        if (session is null)
            return Result.NotFound();

        await repo.DeleteAsync(session, ct);
        await mediator.Publish(new SessionDomainEvent(SessionEventType.SessionEventRemoved, session), ct);

        return Result.Success();
    }
}
