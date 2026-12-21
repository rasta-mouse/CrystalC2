using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text.Json;
using System.Threading.Tasks;
using Client.Tasks.Services;
using ModelContextProtocol;
using ModelContextProtocol.Server;

namespace Client.Mcp.Tools;

[McpServerToolType]
public sealed class TaskTools(TaskService tasks)
{
    [McpServerTool(
        Name = "dispatch_task",
        Title = "Dispatch Task",
        OpenWorld = false,
        UseStructuredContent = true)]
    [Description("Low-level: dispatch a raw task to a beacon session. " +
        "Prefer execute_command for normal use. " +
        "The data parameter must be binary-packed with args_pack, not raw text encoded as base64.")]
    public async Task<TaskEvent[]> DispatchTask(
        [Description("The numeric session/beacon ID")] uint sessionId,
        [Description("The numeric command ID to execute")] uint commandId,
        [Description("Binary payload from args_pack (base64). Do not base64-encode strings directly — use args_pack to create this value.")] string? data = null)
    {
        byte[]? taskData = null;

        if (!string.IsNullOrEmpty(data))
        {
            try
            {
                taskData = Convert.FromBase64String(data);
            }
            catch (FormatException)
            {
                throw new McpException("Invalid base64 in 'data' parameter");
            }
        }

        var events = new List<TaskEvent>();

        try
        {
            await foreach (var ev in tasks.ExecuteTask(sessionId, commandId, taskData))
            {
                var entry = new TaskEvent
                {
                    TaskId = ev.TaskId,
                    CommandId = ev.CommandId,
                    Status = ev.Status.ToString().ToLowerInvariant()
                };

                if (ev.Output is { Length: > 0 })
                    entry.OutputB64 = Convert.ToBase64String(ev.Output);

                events.Add(entry);
            }
        }
        catch (Exception ex)
        {
            throw new McpException($"Task dispatch failed: {ex.Message}");
        }

        return events.ToArray();
    }

    [McpServerTool(
        Name = "args_pack",
        Title = "Pack Arguments",
        ReadOnly = true,
        OpenWorld = false)]
    [Description(
        "Pack typed arguments into a binary buffer and return it as base64. " +
        "Takes a JSON array of entries, each with 'type' and 'value'. " +
        "Supported types: int, short, byte, string, bytes (value as base64).")]
    public string ArgsPack(
        [Description("JSON array of {\"type\":\"int|short|byte|string|bytes\",\"value\":...} entries")] string entries)
    {
        List<PackEntry>? parsed;

        var jsonOpts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        try
        {
            parsed = JsonSerializer.Deserialize<List<PackEntry>>(entries, jsonOpts);
        }
        catch (JsonException ex)
        {
            throw new McpException($"Invalid JSON: {ex.Message}");
        }

        if (parsed is null or { Count: 0 })
            throw new McpException("No entries to pack");

        using var packer = new BufferPacker();

        for (var i = 0; i < parsed.Count; i++)
        {
            var entry = parsed[i];

            if (!Enum.TryParse<PackKind>(entry.Type, ignoreCase: true, out var kind))
                throw new McpException($"Entry {i}: unknown type '{entry.Type}'");

            try
            {
                packer.Put(kind, ConvertValue(kind, entry.Value));
            }
            catch (Exception ex)
            {
                throw new McpException($"Entry {i}: {ex.Message}");
            }
        }

        return Convert.ToBase64String(packer.ToArray());
    }

    private static object? ConvertValue(PackKind kind, JsonElement? value)
    {
        if (value is null)
            return null;

        var v = value.Value;

        return kind switch
        {
            PackKind.Int => v.GetInt32(),
            PackKind.Short => v.GetInt16(),
            PackKind.Byte => (sbyte)v.GetInt32(),
            PackKind.String => v.GetString() ?? string.Empty,
            PackKind.Bytes => Convert.FromBase64String(v.GetString() ?? string.Empty),
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };
    }

    public sealed class TaskEvent
    {
        public uint TaskId { get; set; }
        public uint CommandId { get; set; }
        public string Status { get; set; } = "";
        public string? OutputB64 { get; set; }
    }

    private sealed class PackEntry
    {
        public string Type { get; set; } = string.Empty;
        public JsonElement? Value { get; set; }
    }
}
