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
        var results = new List<PlayerRecord>();
        var matched = 0;
        var unmatched = 0;

        foreach (var espn in espnPlayers)
        {
            var spotracMatch = FindMatch(espn, spotracPlayers);

            if (spotracMatch != null)
            {
                matched++;
                var (salary, source) = DetermineSalary(spotracMatch);
                results.Add(new PlayerRecord
                {
                    Name = espn.Name,
                    Team = espn.Team,
                    Positions = espn.Positions,
                    Salary = salary,
                    SalarySource = source,
                    EspnId = espn.EspnId
                });
            }
            else
            {
                unmatched++;
                LogNearMisses(espn, spotracPlayers);
                results.Add(new PlayerRecord
                {
                    Name = espn.Name,
                    Team = espn.Team,
                    Positions = espn.Positions,
                    Salary = _leagueMinimumSalary,
                    SalarySource = SalarySource.LeagueMinimum_NotFound,
                    EspnId = espn.EspnId
                });
            }
        }

        _logger.Information(
            "Matching complete: {Matched} matched, {Unmatched} unmatched out of {Total} ESPN players",
            matched, unmatched, espnPlayers.Count);

        return results;
    }

    private static SpotracPlayer? FindMatch(EspnPlayer espn, List<SpotracPlayer> spotracPlayers)
    {
        return spotracPlayers.FirstOrDefault(s =>
            s.Name == espn.Name &&
            s.Team == espn.Team &&
            espn.Positions.Contains(s.Position));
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

    private void LogNearMisses(EspnPlayer espn, List<SpotracPlayer> spotracPlayers)
    {
        var nameMatches = spotracPlayers.Where(s => s.Name == espn.Name).ToList();

        if (nameMatches.Count == 0)
        {
            _logger.Warning(
                "No Spotrac match for {PlayerName} (Team: {Team}, Positions: {Positions})",
                espn.Name, espn.Team, string.Join("/", espn.Positions));
            return;
        }

        foreach (var near in nameMatches)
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
