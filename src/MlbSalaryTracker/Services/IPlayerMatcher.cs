using MlbSalaryTracker.Models;

namespace MlbSalaryTracker.Services;

public interface IPlayerMatcher
{
    List<PlayerRecord> Match(List<EspnPlayer> espnPlayers, List<SpotracPlayer> spotracPlayers);
}
