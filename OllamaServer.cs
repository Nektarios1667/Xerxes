using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Xerxes.Helpers;

namespace Xerxes;


public class OllamaServer
{
    private Process? process;
    private readonly HttpClient http = new();

    public const string ServerUrl = "http://localhost:11434";

    public async Task<bool> IsRunningAsync()
    {
        try
        {
            var response = await http.GetAsync(ServerUrl);
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException)
        {
            return false;
        }
    }

    public async Task StartAsync()
    {
        // Don't start another server if one is already running
        if (await IsRunningAsync())
        {
            ChatHandler.Output("Ollama is already running.");
            return;
        }

        ChatHandler.Output("Starting Ollama...");

        var startInfo = new ProcessStartInfo
        {
            FileName = "ollama",
            Arguments = "serve",
            UseShellExecute = false,
            CreateNoWindow = true
        };

        process = Process.Start(startInfo) ?? throw new Exception("Failed to start Ollama.");

        // Wait for the server to become available
        for (int i = 0; i < 20; i++)
        {
            if (await IsRunningAsync())
            {
                ChatHandler.Output("Ollama started successfully.");
                return;
            }

            await Task.Delay(500);
        }

        throw new Exception("Ollama failed to start.");
    }

    public void Stop()
    {
        if (process != null && !process.HasExited)
        {
            ChatHandler.Output("Stopping Ollama...");
            process.Kill(entireProcessTree: true);
            process.WaitForExit();
            ChatHandler.Output("Ollama stopped.");
        }

        process?.Dispose();
        process = null;
    }
}
