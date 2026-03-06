using MlbSalaryTracker.Models;

namespace MlbSalaryTracker.Services;

public interface ISpotracScraper
{
    Task<List<Player>> ScrapePlayersAsync();
}
