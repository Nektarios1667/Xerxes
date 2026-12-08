using System.Diagnostics;
using OllamaSharp;

/// <summary>
/// General computer tools for Xerxes Windows PC Assistant.
/// </summary>
public class ComputerTools
{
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
}