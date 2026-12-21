using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;
using Client.Sessions.Models;
using Client.Sessions.Services;
using ModelContextProtocol;
using ModelContextProtocol.Server;

namespace Client.Mcp.Tools;

[McpServerToolType]
public sealed class SessionTools(SessionService sessions)
{
    [McpServerTool(
        Name = "list_sessions",
        Title = "List Sessions",
        ReadOnly = true,
        OpenWorld = false,
        UseStructuredContent = true)]
    [Description("List all active beacon sessions with their details")]
    public async Task<SessionEntry[]> ListSessions()
    {
        var result = new List<SessionEntry>();

        await foreach (var s in sessions.ListSessions())
        {
            result.Add(new SessionEntry
            {
                SessionId = s.SessionId,
                ListenerId = s.ListenerId,
                User = s.User,
                Host = s.Host,
                Process = s.Process,
                ProcessId = s.ProcessId,
                Arch = s.Flags.HasFlag(Flags.X86Session) ? "x86" : "x64",
                OsArch = s.Flags.HasFlag(Flags.X86System) ? "x86" : "x64",
                Elevated = s.Flags.HasFlag(Flags.Elevated),
                SleepMs = s.Sleep,
                JitterPct = s.Jitter,
                FirstSeen = s.FirstSeen.ToString("o"),
                LastSeen = s.LastSeen.ToString("o"),
                Health = s.Health.ToString().ToLowerInvariant()
            });

            s.Dispose();
        }

        return result.ToArray();
    }

    [McpServerTool(
        Name = "remove_session",
        Title = "Remove Session",
        Destructive = true,
        Idempotent = true,
        OpenWorld = false)]
    [Description("Remove a beacon session by its ID")]
    public async Task<string> RemoveSession(
        [Description("The numeric session ID to remove")] uint sessionId)
    {
        try
        {
            await sessions.RemoveSession(sessionId);
            return $"Session {sessionId} removed";
        }
        catch (Exception ex)
        {
            throw new McpException($"Failed to remove session {sessionId}: {ex.Message}");
        }
    }

    public sealed class SessionEntry
    {
        public uint SessionId { get; set; }
        public uint ListenerId { get; set; }
        public string User { get; set; } = "";
        public string Host { get; set; } = "";
        public string Process { get; set; } = "";
        public uint ProcessId { get; set; }
        public string Arch { get; set; } = "";
        public string OsArch { get; set; } = "";
        public bool Elevated { get; set; }
        public uint SleepMs { get; set; }
        public uint JitterPct { get; set; }
        public string FirstSeen { get; set; } = "";
        public string LastSeen { get; set; } = "";
        public string Health { get; set; } = "";
    }
}
