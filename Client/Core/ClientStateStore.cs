using System;
using System.Diagnostics;
using System.IO;
using System.Text.Json;

namespace Client.Core;

public sealed class ClientStateStore : IClientStateStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    private readonly string _directory;
    private readonly string _path;
    private readonly string _tempPath;

    public ClientState Current { get; private set; } = new();

    public ClientStateStore()
    {
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        _directory = Path.Combine(appData, "CrystalC2");
        _path = Path.Combine(_directory, "state.json");
        _tempPath = _path + ".tmp";
    }

    public void Load()
    {
        if (!File.Exists(_path))
            return;

        try
        {
            using var fs = File.OpenRead(_path);
            var loaded = JsonSerializer.Deserialize<ClientState>(fs, JsonOptions);
            if (loaded is not null)
                Current = loaded;
        }
        catch (Exception ex) when (ex is JsonException or IOException)
        {
            Debug.WriteLine($"[ClientStateStore] failed to read state, quarantining: {ex.Message}");
            TryQuarantine();
            Current = new ClientState();
        }
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(_directory);

            using (var fs = File.Create(_tempPath))
            {
                JsonSerializer.Serialize(fs, Current, JsonOptions);
            }

            File.Move(_tempPath, _path, overwrite: true);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[ClientStateStore] failed to save state: {ex.Message}");
        }
    }

    private void TryQuarantine()
    {
        try
        {
            var stamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
            var target = Path.Combine(_directory, $"state.corrupt-{stamp}.json");
            File.Move(_path, target, overwrite: false);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[ClientStateStore] could not quarantine corrupt state file: {ex.Message}");
        }
    }
}
