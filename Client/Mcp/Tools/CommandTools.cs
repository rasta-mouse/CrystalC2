using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Client.Sessions.Services;
using Client.Tasks.Services;
using ModelContextProtocol;
using ModelContextProtocol.Server;

namespace Client.Mcp.Tools;

[McpServerToolType]
public sealed class CommandTools(ICommandRegistry commands, TaskService tasks)
{
    [McpServerTool(
        Name = "list_commands",
        Title = "List Commands",
        ReadOnly = true,
        OpenWorld = false,
        UseStructuredContent = true)]
    [Description("List all registered session commands (built-in and script-added)")]
    public CommandEntry[] ListCommands()
    {
        var snapshot = commands.Commands.ToArray();
        var result = new List<CommandEntry>();

        foreach (var cmd in snapshot)
        {
            result.Add(new CommandEntry
            {
                CommandId = cmd.CommandId,
                Name = cmd.Name,
                Alias = cmd.Alias,
                Description = cmd.Description,
                Usage = cmd.Usage
            });
        }

        return result.ToArray();
    }

    [McpServerTool(
        Name = "execute_command",
        Title = "Execute Command",
        OpenWorld = false)]
    [Description("Execute a registered command against a beacon session by alias. " +
        "This is the preferred way to run commands - it handles argument parsing and binary packing automatically. " +
        "Returns the collected output.")]
    public async Task<string> ExecuteCommand(
        [Description("The numeric session/beacon ID to run the command on")] uint sessionId,
        [Description("The command alias (e.g. 'sleep', 'exit', 'help')")] string alias,
        [Description("Optional space-separated arguments for the command")] string? args = null)
    {
        var cmd = commands.Commands
            .ToArray()
            .FirstOrDefault(c => string.Equals(c.Alias, alias, StringComparison.OrdinalIgnoreCase));

        if (cmd is null)
            throw new McpException($"Unknown command: {alias}");

        var argv = string.IsNullOrWhiteSpace(args)
            ? []
            : args.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        var ctx = new McpCommandContext(sessionId, cmd, tasks);

        try
        {
            await cmd.Callback(argv, ctx);
        }
        catch (Exception ex)
        {
            throw new McpException($"Command failed: {ex.Message}");
        }

        var output = ctx.GetOutput();
        return string.IsNullOrEmpty(output) ? "Command completed (no output)" : output;
    }

    public sealed class CommandEntry
    {
        public uint CommandId { get; set; }
        public string Name { get; set; } = "";
        public string Alias { get; set; } = "";
        public string Description { get; set; } = "";
        public string Usage { get; set; } = "";
    }
}
