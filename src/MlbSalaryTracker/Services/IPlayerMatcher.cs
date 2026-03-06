using MlbSalaryTracker.Models;

namespace MlbSalaryTracker.Services;

public interface IPlayerMatcher
{
    List<Player> Match(List<Player> espnPlayers, List<Player> spotracPlayers);
}
