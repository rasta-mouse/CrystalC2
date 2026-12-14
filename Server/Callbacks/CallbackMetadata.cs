using System.Buffers.Binary;
using System.Text;

namespace Server.Callbacks;

public sealed class CallbackMetadata
{
    public uint PayloadId { get; private set; }
    public uint SessionId { get; private set; }
    public string Username { get; private set; }
    public string Hostname { get; private set; }
    public string Process { get; private set; }
    public uint ProcessId { get; private set; }
    public ushort Flags { get; private set; }
    public uint Sleep { get; private set; }
    public ushort Jitter { get; private set; }
    
    public static CallbackMetadata? Parse(byte[] data)
    {
        var metadata = new CallbackMetadata();
        var offset = 0;
        
        try
        {
            // session id
            metadata.SessionId = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(offset, sizeof(uint)));
            offset += sizeof(uint);
        
            // username length
            var usernameLength = BinaryPrimitives.ReadInt32LittleEndian(data.AsSpan(offset, sizeof(int)));
            offset += sizeof(int);
        
            // username bytes
            var usernameBytes = data.AsSpan(offset, usernameLength).ToArray();
            metadata.Username = Encoding.UTF8.GetString(usernameBytes);
            offset += usernameLength;
        
            // hostname length
            var hostnameLength = BinaryPrimitives.ReadInt32LittleEndian(data.AsSpan(offset, sizeof(int)));
            offset += sizeof(int);
        
            // hostname bytes
            var hostnameBytes = data.AsSpan(offset, hostnameLength).ToArray();
            metadata.Hostname = Encoding.UTF8.GetString(hostnameBytes);
            offset += hostnameLength;
        
            // process length
            var processLength = BinaryPrimitives.ReadInt32LittleEndian(data.AsSpan(offset, sizeof(int)));
            offset += sizeof(int);
        
            // process bytes
            var processBytes = data.AsSpan(offset, processLength).ToArray();
            metadata.Process = Encoding.UTF8.GetString(processBytes);
            offset += processLength;
        
            // pid
            metadata.ProcessId = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(offset, sizeof(uint)));
            offset += sizeof(uint);
        
            // flags
            var flagBytes = data.AsSpan(offset, sizeof(ushort));
            metadata.Flags = BinaryPrimitives.ReadUInt16LittleEndian(flagBytes);
            offset += sizeof(ushort);

            // sleep
            var sleepBytes = data.AsSpan(offset, sizeof(uint)).ToArray();
            metadata.Sleep = BinaryPrimitives.ReadUInt32LittleEndian(sleepBytes);
            offset += sizeof(uint);
            
            var jitterBytes = data.AsSpan(offset, sizeof(ushort)).ToArray();
            metadata.Jitter = BinaryPrimitives.ReadUInt16LittleEndian(jitterBytes);
        }
        catch
        {
            return null;
        }

        return metadata;
    }
}
