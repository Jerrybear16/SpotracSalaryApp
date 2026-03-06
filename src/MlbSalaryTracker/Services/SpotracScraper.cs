using MlbSalaryTracker.Models;
using Serilog;

namespace MlbSalaryTracker.Services;

public class SpotracScraper : ISpotracScraper
{
    private readonly ILogger _logger;

    public SpotracScraper(ILogger logger)
    {
        _logger = logger;
    }

    public Task<List<Player>> ScrapePlayersAsync()
    {
        throw new NotImplementedException();
    }

    public List<Player> ParseHtml(string html)
    {
        return new List<Player>();
    }
}
