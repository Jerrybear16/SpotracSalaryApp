using FluentAssertions;
using MlbSalaryTracker.Models;
using MlbSalaryTracker.Services;
using Serilog;

namespace MlbSalaryTrackerTests.Integration;

public class EspnScraperTests
{
    private readonly string _fixtureJson;
    private readonly EspnScraper _scraper;

    public EspnScraperTests()
    {
        var fixturePath = FindFixturePath("tests", "MlbSalaryTrackerTests", "Fixtures", "espn-players.json");
        _fixtureJson = File.ReadAllText(fixturePath);
        var logger = new LoggerConfiguration().CreateLogger();
        _scraper = new EspnScraper(logger);
    }

    [Fact]
    public void ParsesAllPlayersFromFixture()
    {
        var players = _scraper.ParseJson(_fixtureJson);

        // Fixture contains ~3788 active players; scraper should return only active ones
        players.Should().HaveCountGreaterThan(3000);
    }

    [Fact]
    public void ParsesPlayerName()
    {
        var players = _scraper.ParseJson(_fixtureJson);

        players.Should().Contain(p => p.Name == "Aaron Judge");
    }

    [Fact]
    public void ParsesPlayerTeam()
    {
        var players = _scraper.ParseJson(_fixtureJson);

        var judge = players.FirstOrDefault(p => p.Name == "Aaron Judge");
        judge.Should().NotBeNull();
        judge!.Team.Should().Be("NYY");
    }

    [Fact]
    public void ParsesPlayerPositions()
    {
        var players = _scraper.ParseJson(_fixtureJson);

        // Ohtani is both a DH (defaultPositionId=10) and SP (eligible slot 14)
        var ohtani = players.FirstOrDefault(p => p.Name == "Shohei Ohtani");
        ohtani.Should().NotBeNull();
        ohtani!.Positions.Should().Contain("DH");
        ohtani!.Positions.Should().Contain("SP");
    }

    [Fact]
    public void HandlesPagination()
    {
        // A full page (response count == page size) indicates more data may exist
        _scraper.HasMorePages(1000, 1000).Should().BeTrue();

        // Fewer results than page size means no more pages
        _scraper.HasMorePages(500, 1000).Should().BeFalse();
    }

    [Fact]
    public void HandlesRowWithMissingData()
    {
        var malformedJson = @"[
            {
                ""active"": true,
                ""fullName"": ""Valid Player"",
                ""defaultPositionId"": 9,
                ""eligibleSlots"": [10, 5, 16, 17],
                ""proTeamId"": 10,
                ""id"": 99999
            },
            {
                ""active"": true,
                ""defaultPositionId"": 3,
                ""eligibleSlots"": [1, 16, 17],
                ""proTeamId"": 15,
                ""id"": 99998
            }
        ]";

        var act = () => _scraper.ParseJson(malformedJson);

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
