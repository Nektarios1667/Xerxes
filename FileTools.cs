using System.Diagnostics;
using OllamaSharp;

/// <summary>
/// File related tools for Xerxes Windows PC Assistant.
/// </summary>
public class FileTools
{
    /// <summary>
    /// Opens the file at the specified file path.
    /// </summary>
    [OllamaTool]
    public static string OpenFile(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) return "File path cannot be empty.";
        //if (!File.Exists(path)) return "File does not exist.";

        try
        {
            // Open the file with its associated Windows application.
            Process.Start(new ProcessStartInfo
            {
                FileName = path,
                UseShellExecute = true
            });

            return "Successfully opened file.";
        }
        catch (Exception ex)
        {
            return $"Failed to open file: {ex.Message}";
        }
    }
    /// <summary>
    /// Opens up file explorer and goes to the specified folder path.
    /// </summary>
    [OllamaTool]
    public static string OpenFolderInExplorer(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) return "Folder path cannot be empty.";
        //if (!Directory.Exists(path)) return "Folder does not exist.";

        try
        {
            // Pass the folder path directly to Windows Explorer.
            Process.Start(new ProcessStartInfo
            {
                FileName = "explorer.exe",
                Arguments = $"\"{path}\"",
                UseShellExecute = true
            });

            return "Successfully opened folder in explorer.";
        }
        catch (Exception ex)
        {
            return $"Failed to open folder: {ex.Message}";
        }
    }
    /// <summary>
    /// Opens the specified program.
    /// </summary>
    [OllamaTool]
    public static string OpenProgram(string program)
    {
        if (string.IsNullOrWhiteSpace(program)) return "Program name or path cannot be empty.";

        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = program,
                UseShellExecute = true
            });

            return "Successfully opened program.";
        }
        catch (Exception ex)
        {
            return $"Failed to open program: {ex.Message}";
        }
    }
}