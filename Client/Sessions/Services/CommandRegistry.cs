using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Client.Sessions.Models;

namespace Client.Sessions.Services;

public interface ICommandRegistry
{
    ObservableCollection<CommandModel> Commands { get; }
    void Register(CommandModel command, object? owner = null);
    void UnregisterByOwner(object owner);
}

public sealed class CommandRegistry : ICommandRegistry
{
    private readonly Dictionary<CommandModel, object?> _owners = new();

    public ObservableCollection<CommandModel> Commands { get; } = [];

    public void Register(CommandModel command, object? owner = null)
    {
        _owners[command] = owner;
        Commands.Add(command);
    }

    public void UnregisterByOwner(object owner)
    {
        var toRemove = _owners
            .Where(kv => ReferenceEquals(kv.Value, owner))
            .Select(kv => kv.Key)
            .ToList();

        foreach (var cmd in toRemove)
        {
            _owners.Remove(cmd);
            Commands.Remove(cmd);
        }
    }
}
