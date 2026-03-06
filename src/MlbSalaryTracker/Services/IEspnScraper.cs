using MlbSalaryTracker.Models;

namespace MlbSalaryTracker.Services;

public interface IEspnScraper
{
    Task<List<Player>> ScrapePlayersAsync();
}
