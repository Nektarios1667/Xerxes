using Markdig.Helpers;
using OllamaSharp;
using OllamaSharp.Tools;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Transactions;
using Xerxes.Tools;
using Xerxes.Helpers;

namespace Xerxes;

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

public class ModelInfo
{
    // Models
    public static ModelInfo Qwen3 = new("qwen3:8b", "Qwen-3", "General-purpose LLM with natural language understanding and generation tasks.", false);
    public static ModelInfo Qwen3Heretic = new("richardyoung/deepseek-r1-0528-qwen3-8b-heretic:IQ3_M", "Qwen-3-Heretic", "Uncensored general-purpose LLM with natural language understanding and generation tasks.", true);
    // Model info properties
    public string FullName { get; set; }
    public string NickName { get; set; }
    public string Description { get; set; }
    public bool IsHeretic { get; set; }
    public ModelInfo(string fullName, string nickName, string description, bool isHeretic)
    {
        FullName = fullName;
        NickName = nickName;
        Description = description;
        IsHeretic = isHeretic;
    }
}


internal class OllamaHandler
{
    public static ModelInfo SelectedModel = ModelInfo.Qwen3; // Change model here
    public static readonly OllamaApiClient APIClient = new(OllamaServer.ServerUrl, SelectedModel.FullName);
    public static readonly OllamaServer OllamaServer = new();
    public Chat? CurrentChat { get; private set; }
    private static readonly List<object> tools;
    public static object[] GetTools() => [.. tools];
    static OllamaHandler()
    {
        tools = GenerateTools();
    }
    public async Task CreateChat(string customInstructions = "")
    {
        ChatHandler.Output("Creating chat...");
        await OllamaServer.StartAsync();

        string behaviors = GetBehaviors();

        CurrentChat = new Chat(APIClient, $"You are a Windows PC Assistant named Xerxes. Your personality is a calm and confident, and you sometimes use dry, witty humor.\n{behaviors}\n{customInstructions}")
        {
            AllowRecursiveToolCalls = true,
            Think = false,
            Options = new OllamaSharp.Models.RequestOptions
            {
                NumCtx = 8192,
                Temperature = 0.3f,
                TopP = 0.6f,
                TopK = 20,
                NumPredict = 1024,
                RepeatPenalty = 1.2f,
            }
        };
        CurrentChat.OnToolCall += (_, call) =>
        {
            ChatHandler.Output($"[{call.Function?.Name}]");
        };

        ChatHandler.Output(" __  _______ ____  __  _______ ____  \n \\ \\/ / ____|  _ \\ \\ \\/ / ____/ ___| \n  \\  /|  _| | |_) | \\  /|  _| \\___ \\ \n  /  \\| |___|  _ <  /  \\| |___ ___) |\n /_/\\_\\_____|_| \\_\\/_/\\_\\_____|____/\n", plaintext: true);
        if (SelectedModel.IsHeretic)
            ChatHandler.Output("   __ _________  ___________________\r\n  / // / __/ _ \\/ __/_  __/  _/ ___/\r\n / _  / _// , _/ _/  / / _/ // /__  \r\n/_//_/___/_/|_/___/ /_/ /___/\\___/\n", plaintext: true);
        ChatHandler.Output("Connected to Xerxes. You can now start chatting with the assistant.");
        ChatHandler.Output("Type 'exit' to quit.\n");
    }


    public async Task<bool> SendMessage(string message)
    {
        if (CurrentChat == null) return false;

        if (message.ToLower() == "exit")
        {
            ChatHandler.Output("Exiting chat...");
            CurrentChat = null;
            OllamaServer.Stop();

            return true;
        }
        ChatHandler.Output("**Xerxes:** [...]", newline: true);
        StringBuilder outputSb = new();
        await foreach (var token in CurrentChat!.SendAsync(message, tools))
        {
            outputSb.Append(token);
        }
        ChatHandler.Output(outputSb.ToString());
        return false;
    }

    public static List<object> GenerateTools()
    {
        // Get all public static methods from FileTools
        var methods = typeof(FileTools).GetMethods(
            BindingFlags.Public |
            BindingFlags.Static |
            BindingFlags.DeclaredOnly 
        ).ToList();
        // Get all public static methods from XerxesTools
        methods.AddRange(typeof(XerxesTools).GetMethods(
            BindingFlags.Public |
            BindingFlags.Static |
            BindingFlags.DeclaredOnly
        ));
        // Get all public static methods from ComputerTools
        methods.AddRange(typeof(ComputerTools).GetMethods(
            BindingFlags.Public |
            BindingFlags.Static |
            BindingFlags.DeclaredOnly
        ));
        // Get all public static methods from InputTools
        methods.AddRange(typeof(InputTools).GetMethods(
            BindingFlags.Public |
            BindingFlags.Static |
            BindingFlags.DeclaredOnly
        ));
        // Get all public static methods from WebTools
        methods.AddRange(typeof(WebTools).GetMethods(
            BindingFlags.Public |
            BindingFlags.Static |
            BindingFlags.DeclaredOnly
        ));
        // Get all public static methods from SpotifyTools
        methods.AddRange(typeof(SpotifyTools).GetMethods(
            BindingFlags.Public |
            BindingFlags.Static |
            BindingFlags.DeclaredOnly
        ));

        // Get the names of their generated tool classes
        var toolNames = methods
            .Select(method => method.Name + "Tool")
            .ToHashSet();

        // Create instances of the generated tool classes
        return typeof(FileTools).Assembly.GetTypes()
            .Where(type => type.Namespace == typeof(FileTools).Namespace)
            .Where(type => toolNames.Contains(type.Name))
            .Where(type =>
                typeof(IInvokableTool).IsAssignableFrom(type) ||
                typeof(IAsyncInvokableTool).IsAssignableFrom(type))
            .Select(type => Activator.CreateInstance(type))
            .Where(tool => tool != null)
            .Cast<object>()
            .ToList();
    }
    public string GetBehaviors()
    {
        if (!File.Exists("Settings/Behaviors.txt")) return "";

        var behaviors = File.ReadAllLines("Settings/Behaviors.txt");
        return string.Join("\n", behaviors);
    }
}
