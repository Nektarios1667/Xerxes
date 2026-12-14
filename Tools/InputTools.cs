using System.Diagnostics;
using OllamaSharp;
using WindowsInput;

namespace Xerxes.Tools
{
/// <summary>
/// Keyboard and mouse tools for Xerxes Windows PC Assistant.
/// </summary>
public class InputTools
{
    private static readonly InputSimulator sim = new();
    /// <summary>
    /// Clicks the left mouse button at the current cursor position.
    /// </summary>
    [OllamaTool]
    public static string ClickLeft()
    {
        // Simulate a left mouse click
        sim.Mouse.LeftButtonClick();
        return "Left mouse button clicked.";
    }
    /// <summary>
    /// Clicks the right mouse button at the current cursor position.
    /// </summary>
    [OllamaTool]
    public static string ClickRight()
    {
        // Simulate a right mouse click
        sim.Mouse.RightButtonClick();
        return "Right mouse button clicked.";
    }
    /// <summary>
    /// Double clicks the left mouse button at the current cursor position.
    /// </summary>
    [OllamaTool]
    public static string DoubleClickLeft()
    {
        // Simulate a left mouse click
        sim.Mouse.LeftButtonDoubleClick();
        return "Left mouse button clicked.";
    }
    /// <summary>
    /// Double clicks the right mouse button at the current cursor position.
    /// </summary>
    [OllamaTool]
    public static string DoubleClickRight()
    {
        // Simulate a right mouse click
        sim.Mouse.RightButtonDoubleClick();
        return "Right mouse button clicked.";
    }
    /// <summary>
    /// Moves mouse cursor to specified position.
    /// </summary>
    [OllamaTool]
    public static string MoveMouse(int x, int y)
    {
        // Simulate a mouse move
        sim.Mouse.MoveMouseToPositionOnVirtualDesktop(x, y);
        return $"Mouse moved to position: ({x}, {y})";
    }
    /// <summary>
    /// Presses the specified key.
    /// </summary>
    [OllamaTool]
    public static string PressKey(string key)
    {
        // Simulate a key press
        sim.Keyboard.KeyPress((WindowsInput.Native.VirtualKeyCode)Enum.Parse(typeof(WindowsInput.Native.VirtualKeyCode), key, true));
        return $"Key pressed: {key}";
    }
    /// <summary>
    /// Types the specified text at the current cursor position.
    /// </summary>
    [OllamaTool]
    public static string TypeText(string text)
    {
        // Simulate typing the specified text
        sim.Keyboard.TextEntry(text);
        return $"Typed text: {text}";
    }
}
}