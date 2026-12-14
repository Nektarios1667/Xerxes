using System;
using System.Collections.Generic;
using System.Text;
using MarkdownToRtf;

namespace Xerxes.Helpers;

internal static class ChatHandler
{
    private static List<string> Chat = [];
    public static void Output(string message, bool newline = true, bool plaintext = false)
    {
        if (newline) message += "\n";

        Console.Write(message);
        Chat.Add(message);

        if (plaintext)
            ChatUI.Instance?.OutputPlaintext(message);
        else
            ChatUI.Instance?.Output(message);
    }
    public static string GetAllText()
    {
        return string.Join("\n", Chat);
    }
}
