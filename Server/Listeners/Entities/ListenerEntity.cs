using CrystalC2.Listeners.Services;
using Server.Core;
using Server.Listeners.Events;

namespace Server.Listeners.Entities;

public sealed class ListenerEntity : EntityBase
{
    public string Name { get; private init; }
    public ushort BindPort { get; private init; }
    public string? X86FileName { get; private init; }
    public byte[]? X86FileBytes { get; private init; }
    public string? X64FileName { get; private init; }
    public byte[]? X64FileBytes { get; private init; }
    public string? Variables { get; private init; }

    public static ListenerEntity Create(
        string name,
        ushort bindPort,
        string? x86FileName = null,
        byte[]? x86File = null,
        string? x64FileName = null,
        byte[]? x64File = null,
        string? variables = null)
    {
        var listener = new ListenerEntity
        {
            Id = BitConverter.ToUInt32(Guid.CreateVersion7().ToByteArray()),
            Name = name,
            BindPort = bindPort,
            X86FileName = x86FileName,
            X86FileBytes = x86File,
            X64FileName = x64FileName,
            X64FileBytes = x64File,
            Variables = variables
        };
        
        listener.RegisterDomainEvent(new ListenerDomainEvent(ListenerEventType.ListenerEventAdded, listener));
        return listener;
    }
}
