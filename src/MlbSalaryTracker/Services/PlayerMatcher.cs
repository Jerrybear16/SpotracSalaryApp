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
        return new List<PlayerRecord>();
    }
}
