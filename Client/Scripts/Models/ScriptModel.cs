using System;
using Client.Scripts.Services;
using NLua;

namespace Client.Scripts.Models;

public sealed class ScriptModel(string path) : IDisposable
{
    public string Path { get; } = path;
    public Lua Instance { get; } = new();

    internal ScriptBridge? Bridge { get; private set; }

    internal bool Initialize(ScriptBridge bridge)
    {
        Bridge = bridge;
        bridge.Attach(Instance);

        try
        {
            Instance.DoFile(Path);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public void Dispose() => Instance.Dispose();
}
