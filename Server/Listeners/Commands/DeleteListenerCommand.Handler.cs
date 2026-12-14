using Ardalis.Result;
using CrystalC2.Listeners.Services;
using Mediator;
using Server.Core;
using Server.Listeners.Entities;
using Server.Listeners.Events;
using Server.Listeners.Services;
using Server.Listeners.Specifications;

namespace Server.Listeners.Commands;

public sealed class DeleteListenerCommandHandler(
    ListenerManager manager,
    IRepository<ListenerEntity> repository,
    IMediator mediator)
    : ICommandHandler<DeleteListenerCommand, Result>
{
    public async ValueTask<Result> Handle(
        DeleteListenerCommand cmd,
        CancellationToken ct)
    {
        var instance = manager.GetById(cmd.Id);

        if (instance is not null)
        {
            instance.Stop();
            manager.Remove(instance);
        }
        
        var spec = new GetListenerByIdSpec(cmd.Id);
        var listener = await repository.FirstOrDefaultAsync(spec, ct);

        if (listener is null)
            return Result.NotFound();
        
        await repository.DeleteAsync(listener, ct);

        var ev = new ListenerDomainEvent(ListenerEventType.ListenerEventDeleted, listener);
        await mediator.Publish(ev, ct);
        
        return Result.Success();
    }
}
