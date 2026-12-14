
using AngleSharp;
using System.Net.Http;
using System.Net.Http.Headers;

public static class WebScraper
{
    private static readonly HttpClient _httpClient = new()
    {
        Timeout = TimeSpan.FromSeconds(20)
    };

    static WebScraper()
    {
        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 Chrome/131.0.0.0 Safari/537.36"
        );

        _httpClient.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("text/html")
        );
    }

    public static async Task<string> ScrapeWebsite(string url)
    {
        try
        {
            using var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                return $"Website returned HTTP {(int)response.StatusCode} ({response.ReasonPhrase}).";

            string html = await response.Content.ReadAsStringAsync();

            var context = BrowsingContext.New(Configuration.Default);
            var document = await context.OpenAsync(req => req.Content(html));

            // Remove unnecessary elements
            foreach (var element in document.QuerySelectorAll("script, style, nav, footer, header, noscript, iframe, svg"))
                element.Remove();

            // Extract readable text
            return document.Body?.TextContent ?? "";
        }
        catch (HttpRequestException ex)
        {
            return $"HTTP request failed: {ex.Message}";
        }
        catch (TaskCanceledException)
        {
            return "Website request timed out.";
        }
    }
    public static async Task<string> ScrapeWikipediaPage(string page)
    {
        try
        {
            string url = $"https://en.wikipedia.org/wiki/{Uri.EscapeDataString(page)}";
            return await ScrapeWebsite(url);
        }
        catch (Exception ex)
        {
            return $"Failed to scrape Wikipedia page: {ex.Message}";
        }
    }
}
