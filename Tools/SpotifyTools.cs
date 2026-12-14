using OllamaSharp;
using Xerxes;
using System;
using System.Collections.Generic;
using System.Text;
using WindowsInput;
using WindowsInput.Native;

namespace Xerxes.Tools
{
/// <summary>
/// Tools used for controlling media and spotify.
/// </summary>
public class SpotifyTools
{
    private static InputSimulator sim = new();
    /// <summary>
    /// Plays the specified song from Liked Songs on Spotify.
    /// </summary>
    [OllamaTool]
    public static string PlayLikedSong(string songName)
    {
        if (string.IsNullOrWhiteSpace(songName)) return "Song name cannot be empty.";
        try
        {
            // Logic to play the specified song from Liked Songs on Spotify
            // This is a placeholder for actual implementation
            return $"Playing '{songName}' from Liked Songs on Spotify.";
        }
        catch (Exception ex)
        {
            return $"Failed to play song: {ex.Message}";
        }
    }
    /// <summary>
    /// Toggles media playing on computer.
    /// </summary>
    [OllamaTool]
    public static string PlayPauseMedia()
    {
        try
        {
            sim.Keyboard.KeyPress(VirtualKeyCode.MEDIA_PLAY_PAUSE);
            return "Playing/Pausing media on computer.";
        }
        catch (Exception ex)
        {
            return $"Failed to play/pause media: {ex.Message}";
        }
    }
    /// <summary>
    /// Stops media on computer.
    /// </summary>
    [OllamaTool]
    public static string StopMedia()
    {
        try
        {
            sim.Keyboard.KeyPress(VirtualKeyCode.MEDIA_STOP);
            return "Stopping media on computer.";
        }
        catch (Exception ex)
        {
            return $"Failed to stop media: {ex.Message}";
        }
    }
    /// <summary>
    /// Skips to next media on computer.
    /// </summary>
    [OllamaTool]
    public static string SkipMedia()
    {
        try
        {
            sim.Keyboard.KeyPress(VirtualKeyCode.MEDIA_NEXT_TRACK);
            return "Skipping to next media on computer.";
        }
        catch (Exception ex)
        {
            return $"Failed to skip media: {ex.Message}";
        }
    }
    /// <summary>
    /// Goes to previous media on computer.
    /// </summary>
    [OllamaTool]
    public static string PreviousMedia()
    {
        try
        {
            sim.Keyboard.KeyPress(VirtualKeyCode.MEDIA_PREV_TRACK);
            return "Going to previous media on computer.";
        }
        catch (Exception ex)
        {
            return $"Failed to go to previous media: {ex.Message}";
        }
    }
}
}