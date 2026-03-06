using System.Text.Json;
using System.Text.Json.Serialization;
using MlbSalaryTracker.Models;
using Serilog;

namespace MlbSalaryTracker.Services;

public class EspnScraper : IEspnScraper
{
    private readonly ILogger _logger;

    private static readonly Dictionary<int, string> PositionMap = new()
    {
        [1] = "SP", [2] = "C", [3] = "1B", [4] = "2B", [5] = "3B",
        [6] = "SS", [7] = "LF", [8] = "CF", [9] = "RF", [10] = "DH", [11] = "RP"
    };

    private static readonly Dictionary<int, string> SlotToPosition = new()
    {
        [0] = "C", [1] = "1B", [2] = "2B", [3] = "SS", [4] = "3B",
        [5] = "OF", [8] = "LF", [9] = "CF", [10] = "RF",
        [12] = "DH", [14] = "SP", [15] = "RP"
    };

    private static readonly Dictionary<int, string> TeamMap = new()
    {
        [0] = "FA", [1] = "BAL", [2] = "BOS", [3] = "LAA", [4] = "CHW",
        [5] = "CLE", [6] = "DET", [7] = "KC", [8] = "MIL", [9] = "MIN",
        [10] = "NYY", [11] = "OAK", [12] = "SEA", [13] = "TEX", [14] = "TOR",
        [15] = "ATL", [16] = "CHC", [17] = "CIN", [18] = "HOU", [19] = "LAD",
        [20] = "WSH", [21] = "NYM", [22] = "PHI", [23] = "PIT", [24] = "STL",
        [25] = "SD", [26] = "SF", [27] = "COL", [28] = "MIA", [29] = "ARI", [30] = "TB"
    };

    public EspnScraper(ILogger logger)
    {
        _logger = logger;
    }

    public Task<List<EspnPlayer>> ScrapePlayersAsync()
    {
        throw new NotImplementedException();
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

    public bool HasMorePages(int responseCount, int pageSize)
    {
        return responseCount >= pageSize;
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

            if (!TeamMap.TryGetValue(entry.ProTeamId, out var team))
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

    private static List<string> DerivePositions(int defaultPositionId, List<int> eligibleSlots)
    {
        var positions = new HashSet<string>();

        if (PositionMap.TryGetValue(defaultPositionId, out var primary))
            positions.Add(primary);

        foreach (var slot in eligibleSlots)
        {
            if (SlotToPosition.TryGetValue(slot, out var pos))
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
