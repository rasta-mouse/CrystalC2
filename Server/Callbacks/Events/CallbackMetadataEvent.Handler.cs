using Mediator;
using Server.Core;
using Server.Sessions.Entities;
using Server.Sessions.Specifications;

namespace Server.Callbacks.Events;

public sealed class CallbackMetadataEventHandler(
    IRepository<SessionEntity> repository)
    : INotificationHandler<CallbackMetadataEvent>
{
    public async ValueTask Handle(
        CallbackMetadataEvent ev,
        CancellationToken ct)
    {
        if (ev.Data is not CallbackMetadata metadata)
            return;
        
        // do we already have a session?
        var spec = new GetSessionByIdSpec(metadata.SessionId);
        var session = await repository.FirstOrDefaultAsync(spec, ct);

        if (session is null)
        {
            // no, it's a new one
            session = SessionEntity.Create(
                ev.ListenerId,
                metadata.SessionId,
                metadata.Username,
                metadata.Hostname,
                metadata.Process,
                metadata.ProcessId,
                metadata.Flags,
                metadata.Sleep,
                metadata.Jitter);
            
            await repository.AddAsync(session, ct);
        }
        else
        {
            // yes, update its deets
            session.Checkin();
            await repository.UpdateAsync(session, ct);
        }
    }
}
