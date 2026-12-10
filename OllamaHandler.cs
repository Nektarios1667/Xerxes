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
    private readonly List<object> tools;
    public OllamaHandler()
    {
        tools = GenerateTools();
    }
    public async Task CreateChat(string customInstructions = "")
    {
        ChatHandler.Output("Creating chat...");
        await OllamaServer.StartAsync();

        string behaviors = GetBehaviors();

        CurrentChat = new Chat(APIClient, $"You are a Windows PC Assistant named Xerxes. Do not use any markdown in your responses, but rather plain text. Your personality is a calm and confident, and you occasionaly throw in some smart, witty humor.\n{behaviors}\n{customInstructions}")
        {
            AllowRecursiveToolCalls = true,
            Options = new OllamaSharp.Models.RequestOptions
            {
                NumCtx = 8192,
                Temperature = 0.2f,
                TopP = 0.9f,
                TopK = 40,
                NumPredict = 1024,
                RepeatPenalty = 1.1f,
            }
        };
        CurrentChat.OnToolCall += (_, call) =>
        {
            ChatHandler.Output($"[Tool] {call.Function?.Name}");
        };

            ChatHandler.Output(" __  _______ ____  __  _______ ____  \n \\ \\/ / ____|  _ \\ \\ \\/ / ____/ ___| \n  \\  /|  _| | |_) | \\  /|  _| \\___ \\ \n  /  \\| |___|  _ <  /  \\| |___ ___) |\n /_/\\_\\_____|_| \\_\\/_/\\_\\_____|____/\n");
        ChatHandler.Output("Connected to Xerxes. You can now start chatting with the assistant.");
        ChatHandler.Output("Type 'exit' to quit.\n");
    }


    public async Task<bool> Update()
    {
        if (CurrentChat == null) return true;

        ChatHandler.Output("User: ", newline: false);

        string input = Console.ReadLine() ?? "";
        if (input.ToLower() == "exit")
        {
            ChatHandler.Output("Exiting chat...");
            CurrentChat = null;
            OllamaServer.Stop();

            return true;
        }

        ChatHandler.Output("Xerxes: ", newline: true);
        await foreach (var token in CurrentChat!.SendAsync(input, tools))
        {
            ChatHandler.Output(token, newline: false);
        }
        ChatHandler.Output(""); // New line after the response
        return false;
    }

    public static List<object> GenerateTools()
    {
        // Get all public static methods from ComputerTools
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
