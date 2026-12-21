using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;
using Client.Listeners.Services;
using ModelContextProtocol.Server;

namespace Client.Mcp.Tools;

[McpServerToolType]
public sealed class ListenerTools(ListenerService listeners)
{
    [McpServerTool(
        Name = "list_listeners",
        Title = "List Listeners",
        ReadOnly = true,
        OpenWorld = false,
        UseStructuredContent = true)]
    [Description("List all active listeners with their details")]
    public async Task<ListenerEntry[]> ListListeners()
    {
        var result = new List<ListenerEntry>();

        await foreach (var l in listeners.ListListeners())
        {
            result.Add(new ListenerEntry
            {
                Id = l.Id,
                Name = l.Name,
                BindPort = l.BindPort,
                X86Lib = l.X86LibName,
                X64Lib = l.X64LibName,
                Environment = l.Environment
            });
        }

        return result.ToArray();
    }

    public sealed class ListenerEntry
    {
        public uint Id { get; set; }
        public string Name { get; set; } = "";
        public int BindPort { get; set; }
        public string X86Lib { get; set; } = "";
        public string X64Lib { get; set; } = "";
        public string? Environment { get; set; }
    }
}
