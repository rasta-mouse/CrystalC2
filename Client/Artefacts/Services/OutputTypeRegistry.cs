using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Client.Artefacts.Services;

public interface IOutputTypeRegistry
{
    ObservableCollection<OutputType> OutputTypes { get; }
    void Add(string name, string? extension = null, Func<OutputTypeContext, byte[]?>? callback = null);
    void Remove(string name);
    OutputType? Get(string name);
}

public sealed record OutputType(string Name, string Extension, Func<OutputTypeContext, byte[]?>? Callback)
{
    public override string ToString() => Name;
}

public sealed class OutputTypeContext
{
    public required byte[] Coff { get; init; }
    public required string Arch { get; init; }
    public required Dictionary<string, object> Environment { get; init; }
}

public sealed class OutputTypeRegistry : IOutputTypeRegistry
{
    public ObservableCollection<OutputType> OutputTypes { get; } =
    [
        new("coff", "o", null)
    ];

    public void Add(string name, string? extension = null, Func<OutputTypeContext, byte[]?>? callback = null)
    {
        if (OutputTypes.Any(o => o.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            return;

        OutputTypes.Add(new OutputType(name, extension ?? name, callback));
    }

    public void Remove(string name)
    {
        var existing = OutputTypes.FirstOrDefault(o => o.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        
        if (existing is not null)
            OutputTypes.Remove(existing);
    }

    public OutputType? Get(string name)
        => OutputTypes.FirstOrDefault(o => o.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
}
