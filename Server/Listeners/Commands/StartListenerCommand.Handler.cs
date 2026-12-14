using System.Net.Sockets;
using Ardalis.Result;
using Mediator;
using Server.Listeners.Services;

namespace Server.Listeners.Commands;

public sealed class StartListenerCommandHandler(
    ListenerManager manager,
    IServiceScopeFactory factory)
    : ICommandHandler<StartListenerCommand, Result>
{
    public ValueTask<Result> Handle(
        StartListenerCommand cmd,
        CancellationToken ct)
    {
        var instance = new ListenerInstance(
            cmd.Listener.Id,
            cmd.Listener.BindPort,
            factory);

        try
        {
            instance.Start();
            manager.Add(instance);
        }
        catch (SocketException e)
        {
            return ValueTask.FromResult(Result.Error(e.Message));
        }

        return ValueTask.FromResult(Result.Success());
    }
}
