using MlbSalaryTracker.Models;
using Serilog;

namespace MlbSalaryTracker.Services;

public class EspnScraper : IEspnScraper
{
    private readonly ILogger _logger;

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
        return new List<EspnPlayer>();
    }

    public bool HasMorePages(int responseCount, int pageSize)
    {
        return false;
    }
}
