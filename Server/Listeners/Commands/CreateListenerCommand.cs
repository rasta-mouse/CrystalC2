using Ardalis.Result;
using Mediator;
using Server.Listeners.Entities;

namespace Server.Listeners.Commands;

public record CreateListenerCommand(
    string Name,
    ushort BindPort,
    string? X86FileName,
    byte[]? X86File,
    string? X64FileName,
    byte[]? X64File,
    string? Variables)
    : ICommand<Result<ListenerEntity>>;
