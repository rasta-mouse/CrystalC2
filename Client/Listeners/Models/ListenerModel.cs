using System;
using System.Collections.Generic;

namespace Client.Listeners.Models;

public sealed class ListenerModel
{
    public uint Id { get; init; }
    public string Name { get; init; }
    public ushort BindPort { get; init; }
    public string X86LibName { get; init; }
    public byte[]? X86LibBytes { get; init; }
    public string X64LibName { get; init; }
    public byte[]? X64LibBytes { get; init; }

    public string? Environment { get; set; }

    public Dictionary<string, string> Variables
    {
        get
        {
            var dict = new Dictionary<string, string>();

            if (!string.IsNullOrEmpty(Environment))
            {
                var lines = Environment.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                foreach (var line in lines)
                {
                    var parts = line.Split('=');
                    
                    if (parts.Length != 2)
                        continue;
                    
                    dict.Add(parts[0], parts[1]);
                }
            }

            return dict;
        }
    }
}
