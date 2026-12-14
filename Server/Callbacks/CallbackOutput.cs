using System.Buffers.Binary;

namespace Server.Callbacks;

public sealed class CallbackOutput
{
    public uint TaskId { get; set; }
    public uint CallbackType { get; set; }
    public byte[]? Data { get; set; }
    public bool Completed { get; set; }

    public static CallbackOutput? Parse(byte[] data)
    {
        var output = new CallbackOutput();
        var offset = 0;

        try
        {
            // task id
            output.TaskId = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(offset, sizeof(uint)));
            offset += sizeof(uint);
            
            // callback type
            output.CallbackType = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(offset, sizeof(uint)));
            offset += sizeof(uint);
            
            // complete?
            var completed = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(offset, sizeof(uint)));
            output.Completed = completed == 1;
            offset += sizeof(uint);
            
            // output length
            var length = BinaryPrimitives.ReadInt32LittleEndian(data.AsSpan(offset, sizeof(int)));
            offset += sizeof(int);
            
            // data
            var end = offset + length;
            output.Data = data[offset..end];
        }
        catch
        {
            return null;
        }
        
        return output;
    }
}
