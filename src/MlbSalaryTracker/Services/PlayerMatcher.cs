using MlbSalaryTracker.Models;
using Serilog;

namespace MlbSalaryTracker.Services;

public class PlayerMatcher : IPlayerMatcher
{
    private readonly ILogger _logger;
    private readonly int _leagueMinimumSalary;

    public PlayerMatcher(ILogger logger, int leagueMinimumSalary)
    {
        _logger = logger;
        _leagueMinimumSalary = leagueMinimumSalary;
    }

    public List<PlayerRecord> Match(List<EspnPlayer> espnPlayers, List<SpotracPlayer> spotracPlayers)
    {
        var spotracByName = spotracPlayers
            .GroupBy(s => s.Name)
            .ToDictionary(g => g.Key, g => g.ToList());

        var matched = 0;
        var unmatched = 0;
        var results = new List<PlayerRecord>(espnPlayers.Count);

        foreach (var espn in espnPlayers)
        {
            spotracByName.TryGetValue(espn.Name, out var candidates);
            var spotracMatch = FindMatch(espn, candidates);

            if (spotracMatch != null)
            {
                matched++;
                var (salary, source) = DetermineSalary(spotracMatch);
                results.Add(BuildRecord(espn, salary, source));
            }
            else
            {
                unmatched++;
                LogMismatch(espn, candidates);
                results.Add(BuildRecord(espn, _leagueMinimumSalary, SalarySource.LeagueMinimum_NotFound));
            }
        }

        _logger.Information(
            "Matching complete: {Matched} matched, {Unmatched} unmatched out of {Total} ESPN players",
            matched, unmatched, espnPlayers.Count);

        return results;
    }

    private static SpotracPlayer? FindMatch(EspnPlayer espn, List<SpotracPlayer>? candidates)
    {
        if (candidates == null)
            return null;

        return candidates.FirstOrDefault(s =>
            s.Team == espn.Team &&
            espn.Positions.Contains(s.Position));
    }

    private static PlayerRecord BuildRecord(EspnPlayer espn, int salary, SalarySource source)
    {
        return new PlayerRecord
        {
            Name = espn.Name,
            Team = espn.Team,
            Positions = espn.Positions,
            Salary = salary,
            SalarySource = source,
            EspnId = espn.EspnId
        };
    }

    private (int Salary, SalarySource Source) DetermineSalary(SpotracPlayer spotrac)
    {
        if (spotrac.Salary > 0)
            return (spotrac.Salary, SalarySource.Spotrac);

        var source = ClassifyContractStatus(spotrac.ContractStatus);
        return (_leagueMinimumSalary, source);
    }

    private static SalarySource ClassifyContractStatus(string? contractStatus)
    {
        if (string.IsNullOrEmpty(contractStatus))
            return SalarySource.LeagueMinimum_TeamControl;

        if (contractStatus.Contains("UFA", StringComparison.OrdinalIgnoreCase))
            return SalarySource.LeagueMinimum_FreeAgent;

        // Check Pre-Arb before Arb since "Pre-Arb" contains "Arb"
        if (contractStatus.Contains("Pre-Arb", StringComparison.OrdinalIgnoreCase))
            return SalarySource.LeagueMinimum_TeamControl;

        if (contractStatus.Contains("Arb", StringComparison.OrdinalIgnoreCase))
            return SalarySource.LeagueMinimum_Arbitration;

        return SalarySource.LeagueMinimum_TeamControl;
    }

    private void LogMismatch(EspnPlayer espn, List<SpotracPlayer>? candidates)
    {
        if (candidates == null || candidates.Count == 0)
        {
            _logger.Warning(
                "No Spotrac match for {PlayerName} (Team: {Team}, Positions: {Positions})",
                espn.Name, espn.Team, string.Join("/", espn.Positions));
            return;
        }

        foreach (var near in candidates)
        {
            var mismatches = new List<string>();

            if (near.Team != espn.Team)
                mismatches.Add($"team (ESPN: {espn.Team}, Spotrac: {near.Team})");

            if (!espn.Positions.Contains(near.Position))
                mismatches.Add($"position (ESPN: [{string.Join(", ", espn.Positions)}], Spotrac: {near.Position})");

            _logger.Warning(
                "Near-miss for {PlayerName}: matched name but not {MismatchFields}",
                espn.Name, string.Join("; ", mismatches));
        }
    }
}
