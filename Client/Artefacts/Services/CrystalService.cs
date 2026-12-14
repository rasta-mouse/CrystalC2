using System;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Client.Artefacts.Models;

namespace Client.Artefacts.Services;

public sealed class CrystalService
{
    private readonly string _jarPath = Path.Combine(AppContext.BaseDirectory, "External", "crystalpalace.jar");
    private readonly HttpClient _http = new();

    private Process? _server;

    public void Run()
    {
        if (_server is not null)
            return;

        _server = Process.Start(new ProcessStartInfo
        {
            FileName = "java",
            ArgumentList = { "-jar", _jarPath, "server" },
            WorkingDirectory = Path.GetDirectoryName(_jarPath),
            UseShellExecute = false,
            CreateNoWindow = true,
        });
    }

    public async Task<CrystalResponse?> Submit(CrystalRequest request)
    {
        var response = await _http.PostAsJsonAsync("http://localhost:60060/link", request);
        var result = await response.Content.ReadFromJsonAsync<CrystalResponse?>();
        return result;
    }

    public async Task Stop()
    {
        if (_server is null)
            return;

        try
        {
            await _http.GetAsync("http://localhost:60060/die");
        }
        catch
        {
            //
        }
        
        _server.Dispose();
        _server = null;
        
        _http.Dispose();
    }
}
