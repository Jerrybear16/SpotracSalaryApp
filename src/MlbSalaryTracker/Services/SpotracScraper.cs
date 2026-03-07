using HtmlAgilityPack;
using MlbSalaryTracker.Models;
using Serilog;

namespace MlbSalaryTracker.Services;

public class SpotracScraper : ISpotracScraper
{
    private readonly ILogger _logger;
    private readonly HttpClient _httpClient;
    private readonly int _requestDelayMs;
    private const string SpotracUrl = "https://www.spotrac.com/mlb/rankings/player/_/year/2026/sort/cap_total";

    public SpotracScraper(ILogger logger) : this(logger, CreateDefaultHttpClient(), 2000) { }

    public SpotracScraper(ILogger logger, HttpClient httpClient, int requestDelayMs)
    {
        _logger = logger;
        _httpClient = httpClient;
        _requestDelayMs = requestDelayMs;
    }

    private static HttpClient CreateDefaultHttpClient()
    {
        var client = new HttpClient();
        client.DefaultRequestHeaders.UserAgent.ParseAdd("MlbSalaryTracker/1.0");
        client.DefaultRequestHeaders.Accept.ParseAdd("text/html,application/json");
        return client;
    }

    public async Task<List<SpotracPlayer>> ScrapePlayersAsync()
    {
        _logger.Information("Fetching Spotrac MLB salary data from {Url}", SpotracUrl);
        await Task.Delay(_requestDelayMs);
        var html = await _httpClient.GetStringAsync(SpotracUrl);
        return ParseHtml(html);
    }

    public List<SpotracPlayer> ParseHtml(string html)
    {
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        // Player rows are <li> elements containing a rank div with width:65px
        // This distinguishes them from sidebar summary rows (width:30px) and ad banners
        var playerNodes = doc.DocumentNode.SelectNodes(
            "//li[.//div[contains(@style, 'width:65px')]]");

        if (playerNodes == null)
        {
            _logger.Warning("No player rows found in HTML");
            return new List<SpotracPlayer>();
        }

        var players = new List<SpotracPlayer>();
        var skipped = 0;

        foreach (var li in playerNodes)
        {
            if (TryParsePlayerRow(li, out var player))
                players.Add(player);
            else
                skipped++;
        }

        _logger.Information("Parsed {Count} players from Spotrac, skipped {Skipped} rows",
            players.Count, skipped);
        return players;
    }

    private bool TryParsePlayerRow(HtmlNode li, out SpotracPlayer player)
    {
        player = default!;

        try
        {
            var name = ParseName(li);
            if (name == null)
            {
                _logger.Warning("Skipping row: missing player name");
                return false;
            }

            var (team, position) = ParseTeamAndPosition(li);
            if (team == null)
            {
                _logger.Warning("Skipping row for {Name}: missing team", name);
                return false;
            }

            player = new SpotracPlayer
            {
                Name = name,
                Team = team,
                Position = position,
                Salary = ParseSalary(li),
                SalarySource = SalarySource.Spotrac
            };
            return true;
        }
        catch (Exception ex)
        {
            _logger.Warning(ex, "Failed to parse player row");
            return false;
        }
    }

    private static string? ParseName(HtmlNode li)
    {
        var text = li.SelectSingleNode(".//div[@class='link']/a[@class='link']")?.InnerText?.Trim();
        return string.IsNullOrEmpty(text) ? null : text;
    }

    private static (string? Team, string Position) ParseTeamAndPosition(HtmlNode li)
    {
        var text = li.SelectSingleNode(".//small[contains(@class, 'mt-0')]")?.InnerText?.Trim();
        if (string.IsNullOrEmpty(text))
            return (null, "");

        var parts = text.Split(',', 2);
        var team = parts[0].Trim();
        var position = parts.Length > 1 ? parts[1].Trim() : "";
        return (string.IsNullOrEmpty(team) ? null : team, position);
    }

    private static int ParseSalary(HtmlNode li)
    {
        var text = li.SelectSingleNode(".//span[contains(@class, 'medium')]")?.InnerText?.Trim();
        if (string.IsNullOrEmpty(text))
            return 0;

        var cleaned = text.Replace("$", "").Replace(",", "").Trim();
        return int.TryParse(cleaned, out var salary) ? salary : 0;
    }
}
