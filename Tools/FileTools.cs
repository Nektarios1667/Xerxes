using System.Diagnostics;
using OllamaSharp;

namespace Xerxes.Tools
{
/// <summary>
/// File related tools for Xerxes Windows PC Assistant.
/// </summary>
public class FileTools
{
    /// <summary>
    /// Creates a new text file with the specified name and location.
    /// </summary>
    [OllamaTool]
    public static string CreateTextFile(string filename, string content = "")
    {
        if (string.IsNullOrWhiteSpace(filename)) return "Filename cannot be empty.";
        try
        {
            File.WriteAllText(filename, content);
            return $"Successfully created file: {filename}";
        }
        catch (Exception ex)
        {
            return $"Failed to create file: {ex.Message}";
        }
    }
    /// <summary>
    /// Deletes the specified file.
    /// </summary>
    [OllamaTool]
    public static string DeleteFile(string filename)
    {
        if (string.IsNullOrWhiteSpace(filename)) return "Filename cannot be empty.";
        try
        {
            File.Delete(filename);
            return $"Successfully deleted file: {filename}";
        }
        catch (Exception ex)
        {
            return $"Failed to delete file: {ex.Message}";
        }
    }
    /// <summary>
    /// Gets the metadata of the specified file.
    /// </summary>
    [OllamaTool]
    public static string GetFileMetadata(string filename)
    {
        if (string.IsNullOrWhiteSpace(filename)) return "Filename cannot be empty.";
        try
        {
            var fileInfo = new FileInfo(filename);
            return $"File: {fileInfo.FullName}\nSize: {fileInfo.Length} bytes\nCreated: {fileInfo.CreationTime}\nModified: {fileInfo.LastWriteTime}";
        }
        catch (Exception ex)
        {
            return $"Failed to get file metadata: {ex.Message}";
        }
    }
    /// <summary>
    /// Gets all of the files inside of the directory at the specified path.
    /// </summary>
    [OllamaTool]
    public static string GetFolderContents(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) return "Path cannot be empty.";
        try
        {
            var files = Directory.GetFiles(path);
            return string.Join(", ", files);
        }
        catch (Exception ex)
        {
            return $"Failed to get folder contents: {ex.Message}";
        }
    }
    /// <summary>
    /// Moves the specified file.
    /// </summary>
    [OllamaTool]
    public static string MoveFile(string sourcePath, string destinationPath)
    {
        if (string.IsNullOrWhiteSpace(sourcePath) || string.IsNullOrWhiteSpace(destinationPath)) return "Source and destination paths cannot be empty.";
        try
        {
            File.Move(sourcePath, destinationPath);
            return $"Successfully moved file to: {destinationPath}";
        }
        catch (Exception ex)
        {
            return $"Failed to move file: {ex.Message}";
        }
    }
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
    /// Renames the specified file.
    /// </summary>
    [OllamaTool]
    public static string RenameFile(string oldName, string newName)
    {
        if (string.IsNullOrWhiteSpace(oldName) || string.IsNullOrWhiteSpace(newName)) return "File names cannot be empty.";
        try
        {
            File.Move(oldName, newName);
            return $"Successfully renamed file to: {newName}";
        }
        catch (Exception ex)
        {
            return $"Failed to rename file: {ex.Message}";
        }
    }
    /// <summary>
    /// Writes the specified content to a text file at the given path.
    /// </summary>
    [OllamaTool]
    public static string WriteTextFile(string path, string content)
    {
        if (string.IsNullOrWhiteSpace(path)) return "Path cannot be empty.";
        try
        {
            File.WriteAllText(path, content);
            return $"Successfully wrote to file: {path}";
        }
        catch (Exception ex)
        {
            return $"Failed to write to file: {ex.Message}";
        }
    }
}
}