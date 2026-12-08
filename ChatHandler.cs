using System;
using System.Collections.Generic;
using System.Text;

namespace Xerxes;

internal static class ChatHandler
{
    private static List<string> Chat = [];
    public static void Output(string message, bool newline = true)
    {
        Console.Write(message + (newline ? "\n" : ""));
        Chat.Add(message);
    }
}
