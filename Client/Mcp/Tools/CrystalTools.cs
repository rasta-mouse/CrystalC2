using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text.Json;
using System.Threading.Tasks;
using Client.Artefacts.Models;
using Client.Artefacts.Services;
using ModelContextProtocol;
using ModelContextProtocol.Server;

namespace Client.Mcp.Tools;

[McpServerToolType]
public sealed class CrystalTools(CrystalService crystal)
{
    [McpServerTool(
        Name = "crystal_build",
        Title = "Crystal Build",
        OpenWorld = false,
        UseStructuredContent = true)]
    [Description(
        "Submit a payload build request to CrystalPalace. " +
        "Returns the build result including success status, output (base64), and optional YARA rule.")]
    public async Task<BuildResult> CrystalBuild(
        [Description("The build action (default: 'build')")] string? action = null,
        [Description("The spec file to use (default: 'beacon.spec')")] string? spec = null,
        [Description("Target architecture: 'x64' or 'x86' (default: 'x64')")] string? arch = null,
        [Description("Optional JSON array of config strings")] string? config = null,
        [Description("Optional JSON object of environment key-value pairs")] string? env = null,
        [Description("Whether to generate a YARA rule for the output")] bool yara = false)
    {
        var request = new CrystalRequest();

        if (!string.IsNullOrEmpty(action))
            request.Action = action;

        if (!string.IsNullOrEmpty(spec))
            request.Parameters.Spec = spec;

        if (!string.IsNullOrEmpty(arch))
            request.Parameters.Arch = arch;

        request.Yara = yara;

        if (!string.IsNullOrEmpty(config))
        {
            try
            {
                request.Config = JsonSerializer.Deserialize<string[]>(config) ?? [];
            }
            catch (JsonException ex)
            {
                throw new McpException($"Invalid config JSON: {ex.Message}");
            }
        }

        if (!string.IsNullOrEmpty(env))
        {
            try
            {
                var envDict = JsonSerializer.Deserialize<Dictionary<string, string>>(env);

                if (envDict is not null)
                {
                    foreach (var (k, v) in envDict)
                        request.Environment[k] = v;
                }
            }
            catch (JsonException ex)
            {
                throw new McpException($"Invalid env JSON: {ex.Message}");
            }
        }

        CrystalResponse? response;

        try
        {
            response = await crystal.Submit(request);
        }
        catch (Exception ex)
        {
            throw new McpException($"CrystalPalace error: {ex.Message}");
        }

        if (response is null)
            throw new McpException("No response from CrystalPalace");

        var result = new BuildResult
        {
            Success = response.Success,
            Message = response.Message,
            Context = response.Context
        };

        if (response.RawOutput is { Length: > 0 } output)
            result.OutputB64 = Convert.ToBase64String(output);

        if (!string.IsNullOrEmpty(response.Yara))
            result.Yara = response.Yara;

        return result;
    }

    public sealed class BuildResult
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public string? Context { get; set; }
        public string? OutputB64 { get; set; }
        public string? Yara { get; set; }
    }
}
