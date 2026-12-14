using Ardalis.Result;
using Mediator;
using Server.Core;
using Server.Listeners.Entities;
using Server.Listeners.Services;

namespace Server.Listeners.Commands;

public sealed class CreateListenerCommandHandler(
    ListenerManager instances,
    IMediator mediator,
    IRepository<ListenerEntity> repository)
    : ICommandHandler<CreateListenerCommand, Result<ListenerEntity>>
{
    public async ValueTask<Result<ListenerEntity>> Handle(
        CreateListenerCommand cmd,
        CancellationToken ct)
    {
        if (instances.GetByPort(cmd.BindPort) is not null)
            return Result.Error("BindPort in use");
        
        var listener = ListenerEntity.Create(
            cmd.Name,
            cmd.BindPort,
            cmd.X86FileName,
            cmd.X86File,
            cmd.X64FileName,
            cmd.X64File,
            cmd.Variables);
        
        // try to start the listener first because there's no
        // point committing it to the db if startup fails
        var start = new StartListenerCommand(listener);
        var result = await mediator.Send(start, ct);

        if (!result.IsSuccess)
            return result;
        
        // now we can save it
        listener = await repository.AddAsync(listener, ct);
        return Result.Success(listener);
    }
}
