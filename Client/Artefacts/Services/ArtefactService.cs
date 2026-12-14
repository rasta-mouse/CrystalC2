using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Client.Artefacts.Models;
using CrystalC2.Artefacts.Services;
using Google.Protobuf;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;

namespace Client.Artefacts.Services;

public sealed class ArtefactService(CallInvoker invoker)
{
    private readonly ArtefactProtoService.ArtefactProtoServiceClient _client = new(invoker);

    public event Action<ArtefactModel>? ArtefactCreated;
    public event Action<ArtefactModel>? ArtefactDeleted;

    public async IAsyncEnumerable<ArtefactModel> ListArtefacts()
    {
        using var call = _client.ListArtefacts(new Empty());                                                                                                                                                                                                                              
                                                                                                                                                                                                                                                                                                                   
        await foreach (var info in call.ResponseStream.ReadAllAsync())                                                                                                                                                                                                                                             
            yield return ToModel(info);
    }

    public async Task CreateArtefact(
        string name,
        byte[] bytes)
    {
        var req = new CreateArtefactRequest
        {
            Name = name,
            Bytes = ByteString.CopyFrom(bytes)
        };

        _ = await _client.CreateArtefactAsync(req);
    }

    public async Task StreamEvents()
    {
        using var call = _client.StreamEvents(new Empty());

        await foreach (var ev in call.ResponseStream.ReadAllAsync())
        {
            switch (ev.Type)
            {
                case ArtefactEventType.ArtefactEventCreated:
                {
                    ArtefactCreated?.Invoke(ToModel(ev.Artefact));
                    break;
                }
                
                case ArtefactEventType.ArtefactEventDeleted:
                {
                    ArtefactDeleted?.Invoke(ToModel(ev.Artefact));
                    break;
                }
                
                case ArtefactEventType.ArtefactEventUnknown:
                case ArtefactEventType.ArtefactEventError:
                default:
                    break;
            }
        }
    }

    public async Task DeleteArtefact(ArtefactModel artefact)
    {
        var req = new DeleteArtefactRequest
        {
            Id = artefact.Id,
        };

        _ = await _client.DeleteArtefactAsync(req);
    }

    private static ArtefactModel ToModel(ArtefactInfo info)
    {
        return new ArtefactModel
        {
            Id = info.Id,
            Name = info.Name,
            Bytes = info.Bytes.ToByteArray(),
            Creator = info.Creator,
            DateCreated = info.DateCreated.ToDateTimeOffset()
        };
    }
}
