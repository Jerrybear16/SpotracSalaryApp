using FluentAssertions;
using MlbSalaryTracker.Models;
using MlbSalaryTracker.Services;
using Serilog;

namespace MlbSalaryTrackerTests.Integration;

public class SpotracScraperTests
{
    private readonly string _fixtureHtml;
    private readonly SpotracScraper _scraper;

    public SpotracScraperTests()
    {
        var fixturePath = FindFixturePath("tests", "MlbSalaryTrackerTests", "Fixtures", "cap_total.html");
        _fixtureHtml = File.ReadAllText(fixturePath);
        var logger = new LoggerConfiguration().CreateLogger();
        _scraper = new SpotracScraper(logger);
    }

    [Fact]
    public void ParsesAllPlayersFromFixture()
    {
        var players = _scraper.ParseHtml(_fixtureHtml);

        players.Should().HaveCountGreaterThan(500);
    }

    [Fact]
    public void ParsesPlayerName()
    {
        var players = _scraper.ParseHtml(_fixtureHtml);

        players.Should().Contain(p => p.Name == "Juan Soto");
    }

    [Fact]
    public void ParsesPlayerTeam()
    {
        var players = _scraper.ParseHtml(_fixtureHtml);

        var soto = players.FirstOrDefault(p => p.Name == "Juan Soto");
        soto.Should().NotBeNull();
        soto!.Team.Should().Be("NYM");
    }

    [Fact]
    public void ParsesPlayerSalary()
    {
        var players = _scraper.ParseHtml(_fixtureHtml);

        var judge = players.FirstOrDefault(p => p.Name == "Aaron Judge");
        judge.Should().NotBeNull();
        judge!.Salary.Should().Be(40_000_000);
    }

    [Fact]
    public void ParsesContractStatus()
    {
        var players = _scraper.ParseHtml(_fixtureHtml);

        var ohtani = players.FirstOrDefault(p => p.Name == "Shohei Ohtani");
        ohtani.Should().NotBeNull();
        ohtani!.SalarySource.Should().Be(SalarySource.Spotrac);
    }

    [Fact]
    public void HandlesRowWithMissingData()
    {
        var malformedHtml = @"
            <ul class=""list-group mb-4 not-premium"">
                <li class=""list-group-item d-flex justify-content-between align-items-center cursor p-2 pe-3"">
                    <span>
                        <div class=""me-3 fw-bold text-center d-inline-block fs-3"" style=""vertical-align:text-bottom; width:65px;"">1</div>
                        <div class=""text-body d-inline-block"">
                            <div class=""link""><a href=""#"" class=""link"">Valid Player</a></div>
                            <div><small class=""mt-0 d-block""><img src="""" /> NYY, RF</small></div>
                        </div>
                    </span>
                    <span class=""medium"">$1,000,000</span>
                </li>
                <li class=""list-group-item d-flex justify-content-between align-items-center cursor p-2 pe-3"">
                    <span>
                        <div class=""me-3 fw-bold text-center d-inline-block fs-3"" style=""vertical-align:text-bottom; width:65px;"">2</div>
                        <div class=""text-body d-inline-block"">
                        </div>
                    </span>
                    <span class=""medium""></span>
                </li>
            </ul>";

        var act = () => _scraper.ParseHtml(malformedHtml);

        var players = act.Should().NotThrow().Subject;
        players.Should().HaveCount(1);
        players[0].Name.Should().Be("Valid Player");
    }

    private static string FindFixturePath(params string[] pathSegments)
    {
        var dir = Directory.GetCurrentDirectory();
        while (dir != null && !File.Exists(Path.Combine(dir, "MlbSalaryTracker.sln")))
        {
            dir = Directory.GetParent(dir)?.FullName;
        }

        if (dir == null)
            throw new DirectoryNotFoundException("Could not find solution root directory.");

        return Path.Combine(new[] { dir }.Concat(pathSegments).ToArray());
    }
}
