using System.Collections.ObjectModel;
using Client.Artefacts.Services;
using Client.Scripts.Models;
using Client.Sessions.Services;

namespace Client.Scripts.Services;

public interface IScriptService
{
    ObservableCollection<ScriptModel> Scripts { get; }
    bool Load(string path);
    void Unload(ScriptModel script);
}

public sealed class ScriptService(ICommandRegistry commands, IScriptConsole console, CrystalService crystal, IOutputTypeRegistry outputTypes) : IScriptService
{
    public ObservableCollection<ScriptModel> Scripts { get; } = [];

    public bool Load(string path)
    {
        var script = new ScriptModel(path);
        var bridge = new ScriptBridge(commands, script, console, crystal, outputTypes);

        if (!script.Initialize(bridge))
        {
            script.Dispose();
            return false;
        }

        Scripts.Add(script);
        return true;
    }

    public void Unload(ScriptModel script)
    {
        commands.UnregisterByOwner(script);
        script.Bridge?.Detach();
        script.Dispose();
        Scripts.Remove(script);
    }
}
