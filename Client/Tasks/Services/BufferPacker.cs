using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace Client.Tasks.Services;

public sealed class BufferPacker : IDisposable, IAsyncDisposable
{
    private readonly MemoryStream _stream = new();
    private readonly BinaryWriter _writer;

    public BufferPacker()
        => _writer = new BinaryWriter(_stream);

    public BufferPacker Int(int value)
    {
        _writer.Write(value);
        return this;
    }

    public BufferPacker Short(short value)
    {
        _writer.Write(value);
        return this;
    }

    public BufferPacker Byte(sbyte value)
    {
        _writer.Write(value);
        return this;
    }

    public BufferPacker String(string value)
    {
        var bytes = Encoding.UTF8.GetBytes(value);
        _writer.Write(bytes.Length);
        _writer.Write(bytes);
        return this;
    }

    public BufferPacker Bytes(byte[] value)
    {
        _writer.Write(value);
        return this;
    }

    public byte[] ToArray()
        => _stream.ToArray();

    public void Dispose()
    {
        _stream.Dispose();
        _writer.Dispose();
    }

    public async ValueTask DisposeAsync()
    {
        await _stream.DisposeAsync();
        await _writer.DisposeAsync();
    }
}

public enum PackKind
{
    Int,
    Short,
    Byte,
    String,
    Bytes
}

public static class BufferPackerExtensions
{
    public static BufferPacker Put(this BufferPacker packer, PackKind kind, object? value)
    {
        return kind switch
        {
            PackKind.Int => packer.Int(Convert.ToInt32(value)),
            PackKind.Short => packer.Short(Convert.ToInt16(value)),
            PackKind.Byte => packer.Byte(Convert.ToSByte(value)),
            PackKind.String => packer.String(Convert.ToString(value) ?? string.Empty),
            PackKind.Bytes => packer.Bytes(value switch
            {
                byte[] b => b,
                string s => Encoding.UTF8.GetBytes(s),
                _ => throw new ArgumentException($"bytes value must be byte[] or string, got {value?.GetType().Name ?? "null"}")
            }),
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null)
        };
    }
}
