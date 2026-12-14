using CrystalC2.Artefacts.Services;
using Google.Protobuf;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Mediator;
using Server.Artefacts.Commands;
using Server.Artefacts.Entities;
using Server.Artefacts.Events;
using Server.Artefacts.Queries;
using Server.Core;

namespace Server.Artefacts.Services;

public sealed class ArtefactService(
    IMediator mediator,
    IBroker<ArtefactDomainEvent> broker)
    : ArtefactProtoService.ArtefactProtoServiceBase
{
    public override async Task<ArtefactEvent> CreateArtefact(
        CreateArtefactRequest req,
        ServerCallContext ctx)
    {
        var user = ctx.RequestHeaders.GetValue("Authorization") ?? "unknown";

        var cmd = new CreateArtefactCommand(
            req.Name,
            req.Bytes.ToByteArray(),
            user);

        var result = await mediator.Send(cmd, ctx.CancellationToken);

        if (!result.IsSuccess)
        {
            return new ArtefactEvent
            {
                Type = ArtefactEventType.ArtefactEventError,
                Errors = { result.Errors }
            };
        }

        return new ArtefactEvent
        {
            Type = ArtefactEventType.ArtefactEventCreated,
            Artefact = ToInfo(result.Value)
        };
    }

    public override async Task ListArtefacts(
        Empty _,
        IServerStreamWriter<ArtefactInfo> stream,
        ServerCallContext ctx)
    {
        var query = new ListArtefactsQuery();
        var artefacts = await mediator.Send(query, ctx.CancellationToken);
        
        foreach (var artefact in artefacts)
            await stream.WriteAsync(ToInfo(artefact), ctx.CancellationToken);
    }

    public override async Task<ArtefactEvent> DeleteArtefact(
        DeleteArtefactRequest req,
        ServerCallContext ctx)
    {
        var cmd = new DeleteArtefactCommand(req.Id);
        var result = await mediator.Send(cmd, ctx.CancellationToken);

        if (!result.IsSuccess)
        {
            return new ArtefactEvent
            {
                Type = ArtefactEventType.ArtefactEventError,
                Errors = { result.Errors }
            };
        }

        return new ArtefactEvent
        {
            Type = ArtefactEventType.ArtefactEventDeleted,
            Artefact = new ArtefactInfo { Id = req.Id }
        };
    }

    public override async Task StreamEvents(
        Empty _,
        IServerStreamWriter<ArtefactEvent> stream,
        ServerCallContext ctx)
    {
        var (reader, subscription) = broker.Subscribe();

        using (subscription)
        {
            try
            {
                await foreach (var ev in reader.ReadAllAsync(ctx.CancellationToken))
                {
                    await stream.WriteAsync(new ArtefactEvent
                    {
                        Type = ev.Type,
                        Artefact = ToInfo(ev.Artefact)
                    }, ctx.CancellationToken);
                }
            }
            catch (OperationCanceledException)
            {
                // client cancelled
            }
        }
    }

    private static ArtefactInfo ToInfo(ArtefactEntity artefact)
    {
        return new ArtefactInfo
        {
            Id = artefact.Id,
            Name = artefact.Name,
            Bytes = ByteString.CopyFrom(artefact.Bytes),
            Creator = artefact.Creator,
            DateCreated = Timestamp.FromDateTimeOffset(artefact.DateCreated)
        };
    }
}
