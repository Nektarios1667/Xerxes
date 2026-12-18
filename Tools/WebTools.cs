using OllamaSharp;
using OllamaSharp.Models;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Xerxes;

namespace Xerxes.Tools;

/// <summary>
/// Web tools for Xerxes Windows PC Assistant options.
/// </summary>
public class WebTools
{
    /// <summary>
    /// Collects text from the specified URL.
    /// </summary>
    [OllamaTool]
    public static Task<string> GetWebsiteText(string url)
    {
        if (string.IsNullOrWhiteSpace(url)) return Task.FromResult("URL cannot be empty.");
        try
        {
            var response = WebScraper.ScrapeWebsite(url);
            return response;
        }
        catch (Exception ex)
        {
            return Task.FromResult($"Failed to get website text: {ex.Message}");
        }
    }
    /// <summary>
    /// Searches for specified information from a Wikipedia page.
    /// </summary>
    [OllamaTool]
    public static Task<string> GetWikipediaInformation(string page)
    {
        if (string.IsNullOrWhiteSpace(page)) return Task.FromResult("Page cannot be empty.");
        try
        {
            var response = WebScraper.ScrapeWikipediaPage(page);
            return response;
        }
        catch (Exception ex)
        {
            return Task.FromResult($"Failed to get Wikipedia information: {ex.Message}");
        }
    }
    /// <summary>Opens the specified url in a new Chrome window</summary>
    [OllamaTool]
    public static Task<string> OpenUrl(string url)
    {
        if (string.IsNullOrWhiteSpace(url)) return Task.FromResult("URL cannot be empty.");
        try
        {
            Process.Start(new ProcessStartInfo("chrome", url) { UseShellExecute = true });

            return Task.FromResult($"Opened URL: {url}");
        }
        catch (Exception ex)
        {
            return Task.FromResult($"Failed to open URL: {ex.Message}");
        }
    }
}