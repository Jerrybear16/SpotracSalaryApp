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

    public SpotracScraper(ILogger logger) : this(logger, new HttpClient(), 2000) { }

    public SpotracScraper(ILogger logger, HttpClient httpClient, int requestDelayMs)
    {
        _logger = logger;
        _httpClient = httpClient;
        _requestDelayMs = requestDelayMs;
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

        var players = new List<SpotracPlayer>();
        var skipped = 0;

        // Player rows are <li> elements containing a rank div with width:65px
        // This distinguishes them from sidebar summary rows (width:30px) and ad banners
        var playerNodes = doc.DocumentNode.SelectNodes(
            "//li[.//div[contains(@style, 'width:65px')]]");

        if (playerNodes == null)
        {
            _logger.Warning("No player rows found in HTML");
            return players;
        }

        foreach (var li in playerNodes)
        {
            try
            {
                var nameNode = li.SelectSingleNode(".//div[@class='link']/a[@class='link']");
                var name = nameNode?.InnerText?.Trim();
                if (string.IsNullOrEmpty(name))
                {
                    skipped++;
                    _logger.Warning("Skipping row: missing player name");
                    continue;
                }

                var smallNode = li.SelectSingleNode(".//small[contains(@class, 'mt-0')]");
                var teamPosText = smallNode?.InnerText?.Trim();
                string team = "";
                string position = "";
                if (!string.IsNullOrEmpty(teamPosText))
                {
                    var parts = teamPosText.Split(',', 2);
                    team = parts[0].Trim();
                    position = parts.Length > 1 ? parts[1].Trim() : "";
                }

                if (string.IsNullOrEmpty(team))
                {
                    skipped++;
                    _logger.Warning("Skipping row for {Name}: missing team", name);
                    continue;
                }

                var salaryNode = li.SelectSingleNode(".//span[contains(@class, 'medium')]");
                var salaryText = salaryNode?.InnerText?.Trim()
                    .Replace("$", "").Replace(",", "").Trim() ?? "";
                int.TryParse(salaryText, out var salary);

                players.Add(new SpotracPlayer
                {
                    Name = name,
                    Team = team,
                    Position = position,
                    Salary = salary,
                    SalarySource = SalarySource.Spotrac
                });
            }
            catch (Exception ex)
            {
                skipped++;
                _logger.Warning(ex, "Failed to parse player row");
            }
        }

        _logger.Information("Parsed {Count} players from Spotrac, skipped {Skipped} rows",
            players.Count, skipped);
        return players;
    }
}
