using System.Collections.Generic;
using System.Text;
using Client.Sessions.Models;
using Client.Sessions.Services;
using Client.Tasks.Models;
using Client.Tasks.Services;

namespace Client.Mcp;

internal sealed class McpCommandContext(uint beaconId, CommandModel command, TaskService tasks) : ICommandContext
{
    private readonly StringBuilder _output = new();

    public uint BeaconId => beaconId;
    public CommandModel Command => command;

    public void Text(string text) => _output.AppendLine(text);
    public void Image(string path) => _output.AppendLine($"[Image: {path}]");
    public void BeaconInfo(string text) => _output.AppendLine($"[*] {text}");
    public void BeaconWarn(string text) => _output.AppendLine($"[!] {text}");
    public void BeaconSuccess(string text) => _output.AppendLine($"[+] {text}");
    public void BeaconError(string text) => _output.AppendLine($"[-] {text}");

    public IAsyncEnumerable<TaskOutputModel> ExecuteTask(uint beaconId, uint commandId, byte[]? data = null)
        => tasks.ExecuteTask(beaconId, commandId, data);

    public string GetOutput()
        => _output.ToString().TrimEnd();
}
