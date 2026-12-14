using System;
using System.Text.Json.Serialization;

namespace Client.Artefacts.Models;

public sealed class CrystalResponse
{
    [JsonPropertyName("output_b64")]
    public string? Output { get; init; }

    public byte[]? RawOutput
        => string.IsNullOrEmpty(Output) ? null : Convert.FromBase64String(Output);

    [JsonPropertyName("success")]
    public bool Success { get; init; }
    
    [JsonPropertyName("context")]
    public string? Context { get; init; }
    
    [JsonPropertyName("message")]
    public string? Message { get; init; }
    
    [JsonPropertyName("yara")]
    public string? Yara { get; init; }
}
