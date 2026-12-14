using CrystalC2.Sessions.Services;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Mediator;
using Server.Core;
using Server.Sessions.Commands;
using Server.Sessions.Entities;
using Server.Sessions.Events;
using Server.Sessions.Queries;

namespace Server.Sessions.Services;

public sealed class SessionService(
    IMediator mediator,
    IBroker<SessionDomainEvent> broker)
    : SessionProtoService.SessionProtoServiceBase
{
    public override async Task ListSessions(
        Empty _,
        IServerStreamWriter<BeaconSession> stream,
        ServerCallContext ctx)
    {
        var cmd = new ListSessionsQuery();
        var sessions = await mediator.Send(cmd, ctx.CancellationToken);

        foreach (var session in sessions)
            await stream.WriteAsync(ToSession(session), ctx.CancellationToken); 
    }

    public override async Task StreamEvents(
        Empty _,
        IServerStreamWriter<SessionEvent> stream,
        ServerCallContext ctx)
    {
        var (reader, subscription) = broker.Subscribe();

        using (subscription)
        {
            try
            {
                await foreach (var ev in reader.ReadAllAsync(ctx.CancellationToken))
                {
                    await stream.WriteAsync(new SessionEvent
                    {
                        Type = ev.Type,
                        Session = ToSession(ev.Session)
                    }, ctx.CancellationToken);
                }
            }
            catch (OperationCanceledException)
            {
                // client cancelled
            }
        }
    }

    public override async Task<Empty> RemoveSession(
        RemoveSessionRequest req,
        ServerCallContext ctx)
    {
        var cmd = new DeleteSessionCommand(req.SessionId);
        _ = await mediator.Send(cmd, ctx.CancellationToken);
        return new Empty();
    }

    private static BeaconSession ToSession(SessionEntity entity)
    {
        return new BeaconSession
        {
            ListenerId = entity.ListenerId,
            SessionId = entity.Id,
            Username = entity.Username,
            Hostname = entity.Hostname,
            Process = entity.Process,
            ProcessId = entity.ProcessId,
            Flags = entity.Flags,
            Sleep = entity.Sleep,
            Jitter = entity.Jitter,
            FirstSeen = Timestamp.FromDateTimeOffset(entity.FirstSeen),
            LastSeen = Timestamp.FromDateTimeOffset(entity.LastSeen),
            Health = (SessionHealth)entity.Status
        };
    }
}
