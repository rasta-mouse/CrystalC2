using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Client.Artefacts.Models;

public class CrystalRequest
{
    [JsonPropertyName("action")]
    public string Action { get; set; } = "build";

    [JsonPropertyName("params")]
    public Parameters Parameters { get; set; } = new();
    
    [JsonPropertyName("config")]
    public string[] Config { get; set; }

    [JsonPropertyName("env")]
    public Dictionary<string, string> Environment { get; set; } = new();
    
    [JsonPropertyName("yara")]
    public bool Yara { get; set; }
}

public class Parameters
{
    [JsonPropertyName("spec")]
    public string Spec { get; set; } = "beacon.spec";
    
    [JsonPropertyName("arch")]
    public string Arch { get; set; } = "x64";
}
