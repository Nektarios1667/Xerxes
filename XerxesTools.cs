using System.Diagnostics;
using System.Runtime.InteropServices;
using OllamaSharp;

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
}