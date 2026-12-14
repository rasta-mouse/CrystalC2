using System.Collections.Generic;

namespace Client.Core;

public sealed record ScriptState(string Path);

public sealed record WindowPlacement(
    double? Width,
    double? Height,
    int? X,
    int? Y,
    bool Maximized);

public sealed class ClientState
{
    public WindowPlacement? Window { get; set; }
    public string? SelectedMenu { get; set; }
    public List<ScriptState> Scripts { get; set; } = [];
}
