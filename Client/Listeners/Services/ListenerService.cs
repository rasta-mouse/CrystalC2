using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Client.Listeners.Models;
using CrystalC2.Listeners.Services;
using Google.Protobuf;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;

namespace Client.Listeners.Services;

public sealed class ListenerService(CallInvoker invoker)
{
    private readonly ListenerProtoService.ListenerProtoServiceClient _client = new(invoker);

    public event Action<ListenerModel>? ListenerCreated;
    public event Action<ListenerModel>? ListenerDeleted;

    public async IAsyncEnumerable<ListenerModel> ListListeners()
    {
        using var call = _client.ListListeners(new Empty());                                                                                                                                                                                                                              
                                                                                                                                                                                                                                                                                                                   
        await foreach (var info in call.ResponseStream.ReadAllAsync())                                                                                                                                                                                                                                             
            yield return ToModel(info);
    }

    public async Task CreateListener(
        string name,
        ushort bindPort,
        string? x86FileName,
        byte[]? x86File,
        string? x64FileName,
        byte[]? x64File,
        string? variables)
    {
        var req = new CreateListenerRequest
        {
            Name = name,
            BindPort = bindPort
        };
        
        if (x86FileName is not null)
            req.X86FileName = x86FileName;
        
        if (x86File is not null)
            req.X86File = ByteString.CopyFrom(x86File);
        
        if (x64FileName is not null)
            req.X64FileName = x64FileName;
        
        if (x64File is not null)
            req.X64File = ByteString.CopyFrom(x64File);
        
        if (!string.IsNullOrEmpty(variables))
            req.Variables = variables;
        
        var resp = await _client.CreateListenerAsync(req);
    }

    public async Task DeleteListener(ListenerModel listener)
    {
        var req = new DeleteListenerRequest { Id = listener.Id };
        _ = await _client.DeleteListenerAsync(req);
        
        // todo raise error(s)
    }

    public async Task StreamEvents()
    {
        using var call = _client.StreamEvents(new Empty());

        await foreach (var ev in call.ResponseStream.ReadAllAsync())
        {
            switch (ev.Type)
            {
                case ListenerEventType.ListenerEventAdded:
                {
                    ListenerCreated?.Invoke(ToModel(ev.Listener));
                    break;
                }

                case ListenerEventType.ListenerEventDeleted:
                {
                    ListenerDeleted?.Invoke(ToModel(ev.Listener));
                    break;
                }
                
                default:
                case ListenerEventType.ListenerEventUnknown:
                case ListenerEventType.ListenerEventError:
                    break;
            }
        }
    }

    private static ListenerModel ToModel(ListenerInfo info)
    {
        return new ListenerModel
        {
            Id = info.Id,
            Name = info.Name,
            BindPort = (ushort)info.BindPort,
            X86LibName = info.X86FileName,
            X86LibBytes = info.HasX86File ? info.X86File.ToByteArray() : null,
            X64LibName = info.X64FileName,
            X64LibBytes = info.HasX64File ? info.X64File.ToByteArray() : null,
            Environment = info.HasVariables ? info.Variables : null
        };
    }
}
