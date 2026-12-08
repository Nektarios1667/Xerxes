using OllamaSharp;
using OllamaSharp.Tools;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Xerxes;


internal class OllamaHandler
{
    public readonly OllamaApiClient APIClient = new("http://localhost:11434", "qwen3:8b");
    public Chat? CurrentChat { get; private set; }
    private readonly List<object> tools;
    public OllamaHandler()
    {
        tools = GenerateTools();
    }
    public void CreateChat(string customInstructions = "")
    {
        string behaviors = GetBehaviors();

        CurrentChat = new Chat(APIClient, $"You are a Windows PC Assistant named Xerxes.\n{behaviors}\n{customInstructions}");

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
            return true;
        }

        ChatHandler.Output("Xerxes: ", newline: false);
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
