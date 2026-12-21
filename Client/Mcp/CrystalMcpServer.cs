using System;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Client.Artefacts.Services;
using Client.Listeners.Services;
using Client.Mcp.Tools;
using Client.Sessions.Services;
using Client.Tasks.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.AspNetCore;
using ModelContextProtocol.Protocol;

namespace Client.Mcp;

public sealed class CrystalMcpServer : IAsyncDisposable
{
    private WebApplication? _app;

    public async Task StartAsync(
        SessionService sessions,
        ListenerService listeners,
        TaskService tasks,
        CrystalService crystal,
        ICommandRegistry commands)
    {
        var port = GetPort();

        try
        {
            var builder = WebApplication.CreateSlimBuilder();

            builder.Logging.ClearProviders();

            // Share the same service instances used by the UI
            builder.Services.AddSingleton(sessions);
            builder.Services.AddSingleton(listeners);
            builder.Services.AddSingleton(tasks);
            builder.Services.AddSingleton(crystal);
            builder.Services.AddSingleton(commands);

            builder.Services
                .AddMcpServer(options =>
                {
                    options.ServerInfo = new Implementation
                    {
                        Name = "crystal-c2",
                        Version = Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "0.0.0"
                    };

                    options.ServerInstructions =
                        "CrystalC2 operator console. Use the tools to list and manage beacon sessions, " +
                        "listeners, and commands. dispatch_task and execute_command send work to live beacons. " +
                        "args_pack encodes typed arguments into the binary format beacons expect. " +
                        "crystal_build submits payload build requests to CrystalPalace.";
                })
                .WithHttpTransport()
                .WithTools<SessionTools>()
                .WithTools<ListenerTools>()
                .WithTools<CommandTools>()
                .WithTools<TaskTools>()
                .WithTools<CrystalTools>();

            _app = builder.Build();
            _app.Urls.Add($"http://localhost:{port}");

            _app.Use(ProtocolShimMiddleware);
            _app.MapMcp();
            _app.MapMcp("/mcp");

            await _app.StartAsync();
        }
        catch (Exception ex)
        {
            await Console.Error.WriteLineAsync($"[MCP] Failed to start on port {port}: {ex.Message}");
            _app = null;
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_app is null)
            return;

        try
        {
            await _app.StopAsync();
            await _app.DisposeAsync();
        }
        catch
        {
            // best-effort shutdown
        }

        _app = null;
    }

    private static async Task ProtocolShimMiddleware(HttpContext ctx, RequestDelegate next)
    {
        // Clients may probe with GET to detect the endpoint exists.
        // Return 200 with an SSE content-type so the client knows this is an MCP endpoint.
        if (ctx.Request.Method == "GET")
        {
            ctx.Response.StatusCode = 200;
            ctx.Response.ContentType = "text/event-stream";
            await ctx.Response.WriteAsync(": mcp endpoint\n\n");
            return;
        }

        if (ctx.Request.Method != "POST")
        {
            await next(ctx);
            return;
        }

        ctx.Request.EnableBuffering();
        var body = await new StreamReader(ctx.Request.Body, Encoding.UTF8, leaveOpen: true).ReadToEndAsync();
        ctx.Request.Body.Position = 0;

        JsonElement root;
        try { root = JsonDocument.Parse(body).RootElement; }
        catch { await next(ctx); return; }

        if (!root.TryGetProperty("method", out var method))
        {
            await next(ctx);
            return;
        }

        var methodName = method.GetString();

        // Handle notifications/initialized by returning 202
        if (methodName == "notifications/initialized")
        {
            ctx.Response.StatusCode = 202;
            return;
        }

        var version = Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "0.0.0";

        switch (methodName)
        {
            // Shim: accept initialize with 2026-07-28 (the SDK rejects it)
            case "initialize":
            {
                var requestedVersion = "";
                if (root.TryGetProperty("params", out var p) && p.TryGetProperty("protocolVersion", out var pv))
                    requestedVersion = pv.GetString() ?? "";

                if (requestedVersion != "2026-07-28")
                {
                    await next(ctx);
                    return;
                }

                var id = root.TryGetProperty("id", out var idEl) ? idEl.GetRawText() : "null";
                var response =
                    "{\"jsonrpc\":\"2.0\",\"id\":" + id +
                    ",\"result\":{\"protocolVersion\":\"2026-07-28\"," +
                    "\"capabilities\":{\"tools\":{}}," +
                    "\"serverInfo\":{\"name\":\"crystal-c2\",\"version\":\"" + version + "\"}," +
                    "\"instructions\":\"CrystalC2 operator console.\"}}";

                ctx.Response.ContentType = "application/json";
                await ctx.Response.WriteAsync(response);
                return;
            }
            
            // Shim: return server/discover as plain JSON instead of SSE
            case "server/discover":
            {
                var id = root.TryGetProperty("id", out var idEl) ? idEl.GetRawText() : "null";
                var response =
                    "{\"jsonrpc\":\"2.0\",\"id\":" + id +
                    ",\"result\":{\"supportedVersions\":[\"2026-07-28\"]," +
                    "\"capabilities\":{\"tools\":{}}," +
                    "\"instructions\":\"CrystalC2 operator console.\"," +
                    "\"resultType\":\"complete\"," +
                    "\"_meta\":{\"io.modelcontextprotocol/serverInfo\":" +
                    "{\"name\":\"crystal-c2\",\"version\":\"" + version + "\"}}}}";

                ctx.Response.ContentType = "application/json";
                await ctx.Response.WriteAsync(response);
                return;
            }
            default:
                await next(ctx);
                break;
        }
    }

    private static int GetPort()
    {
        var env = Environment.GetEnvironmentVariable("CRYSTAL_MCP_PORT");
        return int.TryParse(env, out var port) ? port : 50505;
    }
}
