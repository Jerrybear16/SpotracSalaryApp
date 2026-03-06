using MlbSalaryTracker.Models;

namespace MlbSalaryTracker.Services;

public interface ISpotracScraper
{
    Task<List<SpotracPlayer>> ScrapePlayersAsync();
    List<SpotracPlayer> ParseHtml(string html);
}
