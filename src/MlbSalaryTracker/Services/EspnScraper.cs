using System.Text.Json;
using System.Text.Json.Serialization;
using MlbSalaryTracker.Models;
using Serilog;

namespace MlbSalaryTracker.Services;

public class EspnScraper : IEspnScraper
{
    private readonly ILogger _logger;
    private readonly HttpClient _httpClient;
    private const string EspnApiUrl =
        "https://lm-api-reads.fantasy.espn.com/apis/v3/games/flb/seasons/2026/players?view=kona_player_info";

    public EspnScraper(ILogger logger) : this(logger, CreateDefaultHttpClient()) { }

    public EspnScraper(ILogger logger, HttpClient httpClient)
    {
        _logger = logger;
        _httpClient = httpClient;
    }

    private static HttpClient CreateDefaultHttpClient()
    {
        var client = new HttpClient();
        client.DefaultRequestHeaders.Add("x-fantasy-filter", """{"filterActive":null}""");
        client.DefaultRequestHeaders.Add("x-fantasy-platform", "kona-PROD");
        client.DefaultRequestHeaders.Add("x-fantasy-source", "kona");
        client.DefaultRequestHeaders.Add("Accept", "application/json");
        client.DefaultRequestHeaders.UserAgent.ParseAdd("MlbSalaryTracker/1.0");
        return client;
    }

    public async Task<List<EspnPlayer>> ScrapePlayersAsync()
    {
        _logger.Information("Fetching ESPN fantasy player pool from {Url}", EspnApiUrl);
        var json = await _httpClient.GetStringAsync(EspnApiUrl);
        var players = ParseJson(json);
        _logger.Information("Total ESPN players fetched: {Count}", players.Count);
        return players;
    }

    public List<EspnPlayer> ParseJson(string json)
    {
        var entries = JsonSerializer.Deserialize<List<EspnPlayerDto>>(json) ?? [];
        var players = new List<EspnPlayer>();
        var skipped = 0;

        foreach (var entry in entries)
        {
            if (!entry.Active)
                continue;

            if (TryParseEntry(entry, out var player))
                players.Add(player);
            else
                skipped++;
        }

        _logger.Information("Parsed {Count} active players from ESPN, skipped {Skipped}", players.Count, skipped);
        return players;
    }

    private bool TryParseEntry(EspnPlayerDto entry, out EspnPlayer player)
    {
        player = default!;

        try
        {
            if (string.IsNullOrEmpty(entry.FullName))
            {
                _logger.Warning("Skipping entry {Id}: missing name", entry.Id);
                return false;
            }

            if (!EspnConstants.ProTeamMap.TryGetValue(entry.ProTeamId, out var team))
            {
                _logger.Warning("Skipping {Name}: unknown proTeamId {TeamId}", entry.FullName, entry.ProTeamId);
                return false;
            }

            player = new EspnPlayer
            {
                Name = entry.FullName,
                Team = team,
                Positions = DerivePositions(entry.DefaultPositionId, entry.EligibleSlots ?? []),
                EspnId = entry.Id,
                IsActive = entry.Active
            };
            return true;
        }
        catch (Exception ex)
        {
            _logger.Warning(ex, "Failed to parse ESPN player entry {Id}", entry.Id);
            return false;
        }
    }

    private List<string> DerivePositions(int defaultPositionId, List<int> eligibleSlots)
    {
        var positions = new HashSet<string>();

        if (EspnConstants.PositionMap.TryGetValue(defaultPositionId, out var primary))
            positions.Add(primary);
        else
            _logger.Warning("Unknown defaultPositionId {Id}", defaultPositionId);

        foreach (var slot in eligibleSlots)
        {
            if (EspnConstants.SlotToPosition.TryGetValue(slot, out var pos))
                positions.Add(pos);
        }

        return positions.ToList();
    }

    private class EspnPlayerDto
    {
        [JsonPropertyName("active")]
        public bool Active { get; set; }

        [JsonPropertyName("fullName")]
        public string? FullName { get; set; }

        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("proTeamId")]
        public int ProTeamId { get; set; }

        [JsonPropertyName("defaultPositionId")]
        public int DefaultPositionId { get; set; }

        [JsonPropertyName("eligibleSlots")]
        public List<int>? EligibleSlots { get; set; }
    }
}
