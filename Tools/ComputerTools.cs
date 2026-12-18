using System.Diagnostics;
using System.Threading.Tasks.Dataflow;
using OllamaSharp;
using WindowsInput;

namespace Xerxes.Tools;

/// <summary>
/// General computer tools for Xerxes Windows PC Assistant.
/// </summary>
public class ComputerTools
{
    /// <summary>
    /// Closes the specified program.
    /// </summary>
    [OllamaTool]
    public static string CloseProgram(string program)
    {
        if (string.IsNullOrWhiteSpace(program)) return "Program name or path cannot be empty.";

        try
        {
            // Close program
            foreach (var process in Process.GetProcessesByName(program))
            {
                process.Kill();
            }

            return "Successfully closed program.";
        }
        catch (Exception ex)
        {
            return $"Failed to close program: {ex.Message}";
        }
    }
    /// <summary>
    /// Gets the date and time of the pc.
    /// </summary>
    [OllamaTool]
    public static string GetDateTime()
    {
        try
        {
            return $"Current date and time: {DateTime.Now}";
        }
        catch (Exception ex)
        {
            return $"Failed to get date and time: {ex.Message}";
        }
    }
    /// <summary>
    /// Gets information of the network the pc is connected to.
    /// </summary>
    [OllamaTool]
    public static string GetNetworkInformation()
    {
        try
        {
            var networkInterfaces = System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces();
            var networkInfoList = new List<string>();
            foreach (var networkInterface in networkInterfaces)
            {
                if (networkInterface.OperationalStatus == System.Net.NetworkInformation.OperationalStatus.Up)
                {
                    var ipProperties = networkInterface.GetIPProperties();
                    var ipAddress = ipProperties.UnicastAddresses.FirstOrDefault()?.Address.ToString() ?? "N/A";
                    var macAddress = string.Join(":", networkInterface.GetPhysicalAddress().GetAddressBytes().Select(b => b.ToString("X2")));
                    networkInfoList.Add($"Interface: {networkInterface.Name}\nIP Address: {ipAddress}\nMAC Address: {macAddress}\n");
                }
            }
            return string.Join("\n", networkInfoList);
        }
        catch (Exception ex)
        {
            return $"Failed to get network information: {ex.Message}";
        }
    }
    /// <summary>
    /// Gets information on the pc's storage drives.
    /// </summary>
    [OllamaTool]
    public static string GetStorageInformation()
    {
        // Get all drives
        try
        {
            var drives = DriveInfo.GetDrives();
            var driveInfoList = new List<string>();
            foreach (var drive in drives)
            {
                if (drive.IsReady)
                {
                    driveInfoList.Add($"Drive {drive.Name}: {drive.TotalFreeSpace / (1024 * 1024 * 1024)} GB free of {drive.TotalSize / (1024 * 1024 * 1024)} GB");
                }
            }
            return string.Join("\n", driveInfoList);
        }
        catch (Exception ex)
        {
            return $"Failed to get storage information: {ex.Message}";
        }
    }
    /// <summary>
    /// Gets all running apps.
    /// </summary>
    [OllamaTool]
    public static string GetRunningApps()
    {
        try
        {
            var processes = Process.GetProcesses();
            var processNames = processes.Select(p => p.ProcessName).Distinct().ToList();
            return string.Join(", ", processNames);
        }
        catch (Exception ex)
        {
            return $"Failed to get running apps: {ex.Message}";
        }
    }
    /// <summary>
    /// Gets the general pc volume.
    /// </summary>
    [OllamaTool]
    public static string GetVolume()
    {
        try
        {
            var deviceEnumerator = new NAudio.CoreAudioApi.MMDeviceEnumerator();
            var device = deviceEnumerator.GetDefaultAudioEndpoint(NAudio.CoreAudioApi.DataFlow.Render, NAudio.CoreAudioApi.Role.Multimedia);
            float volume = device.AudioEndpointVolume.MasterVolumeLevelScalar * 100;
            return $"Current volume is {volume}%.";
        }
        catch (Exception ex)
        {
            return $"Failed to get volume: {ex.Message}";
        }
    }
    /// <summary>
    /// Locks the PC.
    /// </summary>
    [OllamaTool]
    public static string LockPC()
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "rundll32.exe",
                Arguments = "user32.dll,LockWorkStation",
                UseShellExecute = true
            });
            return "Successfully locked PC.";
        }
        catch (Exception ex)
        {
            return $"Failed to lock PC: {ex.Message}";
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
    /// <summary>
    /// Reads the contents of the specified file.
    /// </summary>
    [OllamaTool]
    public static string ReadTextFile(string filename)
    {
        if (string.IsNullOrWhiteSpace(filename)) return "Filename cannot be empty.";
        try
        {
            string text = File.ReadAllText(filename);
            return text;
        }
        catch (Exception ex)
        {
            return $"Failed to read file: {ex.Message}";
        }
    }
    /// <summary>
    /// Opens the specified group of apps.
    /// </summary>
    [OllamaTool]
    public static string OpenAppGroup(string group)
    {
        group = group.ToLower().Trim();

        // Programming
        if (group == "programming")
        {
            // Open visual studio code, chrome w/ spotify + chatgpt, and file explorer at C:\Users\nekta\source\repos
            Process.Start(new ProcessStartInfo { FileName = @"C:\Program Files\Google\Chrome\Application\chrome.exe", ArgumentList = { "--new-window", "https://open.spotify.com/collection/tracks", "https://chatgpt.com/" }, UseShellExecute = true });
            Process.Start(new ProcessStartInfo { FileName = @"C:\ProgramData\Microsoft\Windows\Start Menu\Visual Studio.lnk", UseShellExecute = true });
            Process.Start(new ProcessStartInfo { FileName = @"C:\Windows\explorer.exe", Arguments = @"C:\Users\nekta\source\repos", UseShellExecute = true });
        }

        // School work
        else if (group == "school")
        {
            // Open chrome w/ spotify + chatgpt, then another window w/ mcps
            Process.Start(new ProcessStartInfo { FileName = @"C:\Program Files\Google\Chrome\Application\chrome.exe", ArgumentList = { "--new-window", "https://open.spotify.com/collection/tracks", "https://chatgpt.com/" }, UseShellExecute = true });
            Process.Start(new ProcessStartInfo { FileName = @"C:\Program Files\Google\Chrome\Application\chrome.exe", ArgumentList = { "--new-window", "https://myapps.classlink.com/home", @"https://marionschools.instructure.com/?login_success=1" }, UseShellExecute = true });
        }

        // Gaming
        else if (group == "gaming")
        {
            // Open steam, epic games, and discord
            Process.Start(new ProcessStartInfo { FileName = @"C:\Program Files (x86)\Steam\steam.exe", UseShellExecute = true });
            Process.Start(new ProcessStartInfo { FileName = @"C:\Users\nekta\AppData\Local\Epic Games\Launcher\EpicGamesLauncher.exe", UseShellExecute = true });
        }

        // Scrolling
        else if (group == "scrolling")
        {
            // Open chrome w/ spotify + chatgpt, then another window w/ instagram
            Process.Start(new ProcessStartInfo { FileName = @"C:\Program Files\Google\Chrome\Application\chrome.exe", ArgumentList = { "--new-window", "https://open.spotify.com/collection/tracks", "https://chatgpt.com/" }, UseShellExecute = true });
            Process.Start(new ProcessStartInfo { FileName = @"C:\Program Files\Google\Chrome\Application\chrome.exe", ArgumentList = { "--new-window", "https://www.instagram.com/" }, UseShellExecute = true });
        }

        else
            return $"App group '{group}' not recognized.";


        if (string.IsNullOrWhiteSpace(group)) return "App group name cannot be empty.";
        // Implementation for opening app group
        return $"Successfully opened app group: {group}";
    }
    /// <summary>
    /// Sets the general pc volume.
    /// </summary>
    [OllamaTool]
    public static string SetVolume(int volume)
    {
        if (volume < 0 || volume > 100) return "Volume must be between 0 and 100.";
        try
        {
            // Use the Windows API to set the system volume.
            var deviceEnumerator = new NAudio.CoreAudioApi.MMDeviceEnumerator();
            var device = deviceEnumerator.GetDefaultAudioEndpoint(NAudio.CoreAudioApi.DataFlow.Render, NAudio.CoreAudioApi.Role.Multimedia);
            device.AudioEndpointVolume.MasterVolumeLevelScalar = volume / 100.0f;
            return $"Successfully set volume to {volume}%.";
        }
        catch (Exception ex)
        {
            return $"Failed to set volume: {ex.Message}";
        }
    }
    /// <summary>
    /// Takes a screenshot of the entire screen and saves it to the specified path.
    /// </summary>
    [OllamaTool]
    public static string TakeScreenshot(string path)
    {
        try
        {
            var screenBounds = Screen.PrimaryScreen!.Bounds;
            using (var bitmap = new Bitmap(screenBounds.Width, screenBounds.Height))
            {
                using (var g = Graphics.FromImage(bitmap))
                {
                    g.CopyFromScreen(screenBounds.Location, Point.Empty, screenBounds.Size);
                }
                bitmap.Save(path);
            }
            return $"Screenshot saved to {path}.";
        }
        catch (Exception ex)
        {
            return $"Failed to take screenshot: {ex.Message}";
        }
    }
}

