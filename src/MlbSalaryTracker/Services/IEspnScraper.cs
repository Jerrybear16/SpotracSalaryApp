using MlbSalaryTracker.Models;

namespace MlbSalaryTracker.Services;

public interface IEspnScraper
{
    Task<List<EspnPlayer>> ScrapePlayersAsync();
    List<EspnPlayer> ParseJson(string json);
}
