using Mediator;
using Server.Callbacks;
using Server.Callbacks.Events;
using Server.Tasks.Commands;

namespace Server.Listeners.Services;

public sealed class C2Bridge(
    IMediator mediator)
{
    private uint? _session;
    
    public async Task<byte[]> HandleInboundData(uint listenerId, byte[] data)
    {
        using var ms = new MemoryStream(data);
        using var br = new BinaryReader(ms);

        do
        {
            // read callback type
            var type = br.ReadUInt32();
        
            // read length
            var len = br.ReadInt32();
        
            // read data
            var value = br.ReadBytes(len);
        
            // yeet
            await HandleCallback(type, listenerId, value);
            
        } while (ms.Position < ms.Length);
        
        if (_session is null)
        {
            // this shouldn't happen ¯\_(ツ)_/¯
            // basically an empty task
            return new byte[8];
        }

        var cmd = new GetPendingTasksCommand(_session.Value);
        return await mediator.Send(cmd);
    }

    private async Task HandleCallback(uint type, uint listenerId, byte[] data)
    {
        switch (type)
        {
            case 1: // TLV_METADATA
            {
                await HandleMetadataCallback(listenerId, data);
                break;
            }

            case 3: // TLV_OUTPUT
            {
                await HandleOutputCallback(data);
                break;
            }
        }
    }

    private async Task HandleMetadataCallback(uint listenerId, byte[] data)
    {
        var metadata = CallbackMetadata.Parse(data);
        
        if (metadata is null)
            return;
        
        // set current parent if it's null
        _session ??= metadata.SessionId;

        await mediator.Publish(new CallbackMetadataEvent(metadata, listenerId));
    }

    private async Task HandleOutputCallback(byte[] data)
    {
        var output = CallbackOutput.Parse(data);
        
        if (output is null)
            return;
        
        await mediator.Publish(new CallbackOutputEvent(output));
    }
}
