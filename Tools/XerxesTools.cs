using OllamaSharp;
using OllamaSharp.Models;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Xerxes;
using Xerxes.Helpers;

namespace Xerxes.Tools;

/// <summary>
/// General tools for Xerxes Windows PC Assistant options.
/// </summary>
public class XerxesTools
{
    /// <summary>
    /// Adds a custom instruction to Xerxes' behavior.
    /// </summary>
    [OllamaTool]
    public static string AddBehavior(string instruction)
    {
        if (string.IsNullOrWhiteSpace(instruction)) return "Instruction cannot be empty.";
        if (!File.Exists("Settings/Behaviors.txt")) File.Create("Settings/Behaviors.txt").Dispose();

        File.AppendAllText("Settings/Behaviors.txt", $"{instruction}\n");

        return "Custom instruction added successfully.";
    }
    /// <summary>
    /// Clears all custom instructions from Xerxes' behavior.
    /// </summary>
    [OllamaTool]
    public static string ClearBehaviors()
    {
        if (!File.Exists("Settings/Behaviors.txt")) return "No behaviors found.";

        File.WriteAllText("Settings/Behaviors.txt", "");

        return "All custom instructions cleared successfully.";
    }
    /// <summary>
    /// Collects memory usage information on the current model running.
    /// </summary>
    [OllamaTool]
    public static string GetMemoryInfo()
    {
        var runningModels = OllamaHandler.APIClient.ListRunningModelsAsync();
        var model = runningModels.Result.FirstOrDefault();
        if (model == null) return "No running models found.";

        double totalGb = model.Size / (1024.0 * 1024.0 * 1024.0);
        double vramGb = model.SizeVram / (1024.0 * 1024.0 * 1024.0);
        double ramGb = totalGb - vramGb;

        ChatHandler.Output($"Total Memory: {totalGb:F2} GB");
        ChatHandler.Output($"VRAM Usage:   {vramGb:F2} GB");
        ChatHandler.Output($"RAM Usage:   {ramGb:F2} GB");
        ChatHandler.Output($"Expires At:   {model.ExpiresAt}");
        return "Memory information collected.";
    }
    /// <summary>
    /// Lists all of the availale external tools that Xerxes can use.
    /// </summary>
    [OllamaTool]
    public static string ListAllTools()
    {
        var tools = OllamaHandler.GetTools();
        var toolNames = tools.Select(t => t.GetType().Name).ToList();
        return string.Join("\n", toolNames);
    }
    /// <summary>
    /// Lists all custom instructions from Xerxes' behavior.
    /// </summary>
    [OllamaTool]
    public static string ListBehaviors()
    {
        if (!File.Exists("Settings/Behaviors.txt")) return "No behaviors found.";

        var behaviors = File.ReadAllLines("Settings/Behaviors.txt");
        return string.Join("\n", behaviors);
    }
    /// <summary>
    /// Removes a custom instruction from Xerxes' behavior.
    /// </summary>
    [OllamaTool]
    public static string RemoveBehavior(string instruction)
    {
        if (string.IsNullOrWhiteSpace(instruction)) return "Instruction cannot be empty.";
        if (!File.Exists("Settings/Behaviors.txt")) return "No behaviors found.";

        var behaviors = File.ReadAllLines("Settings/Behaviors.txt");
        var updatedBehaviors = behaviors.Where(b => b != instruction).ToArray();

        File.WriteAllLines("Settings/Behaviors.txt", updatedBehaviors);

        return "Custom instruction removed successfully.";
    }
    /// <summary>
    /// Closes the chat.
    /// </summary>
    [OllamaTool]
    public static string ExitChat()
    {
        ChatHandler.Output("Exiting Xerxes chat...");
        Environment.Exit(0);
        return "Exiting Xerxes chat.";
    }
    /// <summary>
    /// Closes the local Ollama server and exits.
    /// </summary>
    [OllamaTool]
    public static string ExitServer()
    {
        ChatHandler.Output("Exiting Ollama server...");
        OllamaHandler.OllamaServer.Stop();
        Environment.Exit(0);
        return "Exiting Ollama server.";
    }
    /// <summary>
    /// Saves the current chat to a text file at the specified path.
    /// </summary>
    [OllamaTool]
    public static string SaveChat(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) return "Path cannot be empty.";
        try
        {
            var chatHistory = ChatHandler.GetAllText();
            File.WriteAllText(path, chatHistory);
            return $"Chat saved successfully to {path}.";
        }
        catch (Exception ex)
        {
            return $"Failed to save chat: {ex.Message}";
        }
    }
}