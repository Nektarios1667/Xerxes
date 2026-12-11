using OllamaSharp;
using OllamaSharp.Tools;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Transactions;

namespace Xerxes;


internal class OllamaHandler
{
    public static readonly OllamaApiClient APIClient = new(OllamaServer.ServerUrl, "qwen3:8b");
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

        CurrentChat = new Chat(APIClient, $"You are a Windows PC Assistant named Xerxes. Your personality is a calm and confident, and you occasionaly throw in some smart, witty humor.\n{behaviors}\n{customInstructions}")
        {
            AllowRecursiveToolCalls = true,
            Think = false,
            Options = new OllamaSharp.Models.RequestOptions
            {
                NumCtx = 8192,
                Temperature = 0.8f,
                TopP = 0.8f,
                TopK = 30,
                NumPredict = 1024,
                RepeatPenalty = 1.2f,
            }
        };
        CurrentChat.OnToolCall += (_, call) =>
        {
            ChatHandler.Output($"[{call.Function?.Name}]");
        };

        ChatHandler.Output(" __  _______ ____  __  _______ ____  \n \\ \\/ / ____|  _ \\ \\ \\/ / ____/ ___| \n  \\  /|  _| | |_) | \\  /|  _| \\___ \\ \n  /  \\| |___|  _ <  /  \\| |___ ___) |\n /_/\\_\\_____|_| \\_\\/_/\\_\\_____|____/\n", plaintext: true);
        ChatHandler.Output("Connected to Xerxes. You can now start chatting with the assistant.");
        ChatHandler.Output("Type 'exit' to quit.\n");
    }


    public async Task<bool> SendMessage(string message)
    {
        if (CurrentChat == null) return true;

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
