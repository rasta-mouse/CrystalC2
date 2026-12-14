using CrystalC2.Listeners.Services;
using Google.Protobuf;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Mediator;
using Server.Core;
using Server.Listeners.Commands;
using Server.Listeners.Entities;
using Server.Listeners.Events;
using Server.Listeners.Queries;

namespace Server.Listeners.Services;

public sealed class ListenerService(
    IMediator mediator,
    IBroker<ListenerDomainEvent> broker)
    : ListenerProtoService.ListenerProtoServiceBase
{
    public override async Task<ListenerEvent> CreateListener(
        CreateListenerRequest req,
        ServerCallContext ctx)
    {
        var cmd = new CreateListenerCommand(
            req.Name,
            (ushort)req.BindPort,
            req.HasX86FileName ? req.X86FileName : null,
            req.HasX86File ? req.X86File.ToByteArray() : null,
            req.HasX64FileName ? req.X64FileName : null,
            req.HasX64File ? req.X64File.ToByteArray() : null,
            req.HasVariables ? req.Variables : null);

        var result = await mediator.Send(cmd, ctx.CancellationToken);
        
        if (!result.IsSuccess)
        {
            return new ListenerEvent
            {
                Type = ListenerEventType.ListenerEventError,
                Errors = { result.Errors }
            };
        }

        return new ListenerEvent
        {
            Type = ListenerEventType.ListenerEventAdded,
            Listener = ToInfo(result.Value)
        };
    }

    public override async Task<ListenerEvent> DeleteListener(
        DeleteListenerRequest req,
        ServerCallContext ctx)
    {
        var cmd = new DeleteListenerCommand(req.Id);
        var result = await mediator.Send(cmd, ctx.CancellationToken);
        
        if (!result.IsSuccess)
        {
            return new ListenerEvent
            {
                Type = ListenerEventType.ListenerEventError,
                Errors = { result.Errors }
            };
        }

        return new ListenerEvent
        {
            Type = ListenerEventType.ListenerEventDeleted,
            Listener = new ListenerInfo { Id = req.Id }
        };
    }

    public override async Task ListListeners(
        Empty _,
        IServerStreamWriter<ListenerInfo> stream,
        ServerCallContext ctx)
    {
        var query = new ListListenersQuery();
        var listeners = await mediator.Send(query, ctx.CancellationToken);
        
        foreach (var listener in listeners)
            await stream.WriteAsync(ToInfo(listener), ctx.CancellationToken);
    }

    public override async Task StreamEvents(
        Empty _,
        IServerStreamWriter<ListenerEvent> stream,
        ServerCallContext ctx)
    {
        var (reader, subscription) = broker.Subscribe();

        using (subscription)
        {
            try
            {
                await foreach (var ev in reader.ReadAllAsync(ctx.CancellationToken))
                {
                    await stream.WriteAsync(new ListenerEvent
                    {
                        Type = ev.Type,
                        Listener = ToInfo(ev.Listener)
                    }, ctx.CancellationToken);
                }
            }
            catch (OperationCanceledException)
            {
                // client cancelled
            }
        }
    }

    private static ListenerInfo ToInfo(ListenerEntity listener)
    {
        var info = new ListenerInfo
        {
            Id = listener.Id,
            Name = listener.Name,
            BindPort = listener.BindPort
        };
        
        if (listener.X86FileName is not null)
            info.X86FileName = listener.X86FileName;

        if (listener.X86FileBytes is not null)
            info.X86File = ByteString.CopyFrom(listener.X86FileBytes);
        
        if (listener.X64FileName is not null)
            info.X64FileName = listener.X64FileName;
        
        if (listener.X64FileBytes is not null)
            info.X64File = ByteString.CopyFrom(listener.X64FileBytes);
        
        if (!string.IsNullOrEmpty(listener.Variables))
            info.Variables = listener.Variables;

        return info;
    }
}
