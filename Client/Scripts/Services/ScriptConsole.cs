using System.Collections.ObjectModel;
using Avalonia.Threading;

namespace Client.Scripts.Services;

public interface IScriptConsole
{
    ObservableCollection<string> Lines { get; }
    void Write(string message);
    void Clear();
}

public sealed class ScriptConsole : IScriptConsole
{
    public ObservableCollection<string> Lines { get; } = [];

    public void Write(string message)
        => Dispatcher.UIThread.Post(() => Lines.Add(message));

    public void Clear()
        => Dispatcher.UIThread.Post(() => Lines.Clear());
}
