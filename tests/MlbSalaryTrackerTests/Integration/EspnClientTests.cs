using FluentAssertions;
using MlbSalaryTracker.Services;
using Serilog;

namespace MlbSalaryTrackerTests.Integration;

public class EspnClientTests
{
    private readonly string _fixtureJson;
    private readonly EspnScraper _scraper;

    public EspnClientTests()
    {
        var fixturePath = FindFixturePath("tests", "MlbSalaryTrackerTests", "Fixtures", "espn-players.json");
        _fixtureJson = File.ReadAllText(fixturePath);
        var logger = new LoggerConfiguration().CreateLogger();
        _scraper = new EspnScraper(logger);
    }

    [Fact]
    public void DeserializesAllPlayersFromFixture()
    {
        var players = _scraper.ParseJson(_fixtureJson);

        // Fixture has 3,788 active players
        players.Should().HaveCountGreaterThan(500);
    }

    [Fact]
    public void ParsesPlayerName()
    {
        var players = _scraper.ParseJson(_fixtureJson);

        // Aaron Judge ESPN id=33192
        players.Should().Contain(p => p.Name == "Aaron Judge");
    }

    [Fact]
    public void MapsProTeamIdToTeamAbbreviation()
    {
        var players = _scraper.ParseJson(_fixtureJson);

        // Aaron Judge: proTeamId=10 → NYY
        var judge = players.First(p => p.Name == "Aaron Judge");
        judge.Team.Should().Be("NYY");
    }

    [Fact]
    public void MapsDefaultPositionIdToPosition()
    {
        var players = _scraper.ParseJson(_fixtureJson);

        // Aaron Judge: defaultPositionId=9 → RF
        var judge = players.First(p => p.Name == "Aaron Judge");
        judge.Positions.Should().Contain("RF");
    }

    [Fact]
    public void ParsesMultiplePositions()
    {
        var players = _scraper.ParseJson(_fixtureJson);

        // Shohei Ohtani: defaultPositionId=10 (DH), eligibleSlots includes 14 (SP)
        var ohtani = players.First(p => p.Name == "Shohei Ohtani");
        ohtani.Positions.Should().Contain("DH");
        ohtani.Positions.Should().Contain("SP");
    }

    [Fact]
    public void FiltersOutFantasyOnlySlots()
    {
        var players = _scraper.ParseJson(_fixtureJson);

        var fantasyOnlyDesignations = new[] { "UTIL", "BE", "IL", "P", "NA" };
        players.Should().AllSatisfy(p =>
            p.Positions.Should().NotContain(fantasyOnlyDesignations));
    }

    [Fact]
    public void SkipsInactivePlayers()
    {
        var players = _scraper.ParseJson(_fixtureJson);

        // Fixture has 22,721 total players but only 3,788 active
        players.Should().HaveCountGreaterThan(500);
        players.Count.Should().BeLessThan(22721);
    }

    [Fact]
    public void HandlesUnknownProTeamId()
    {
        var json = """
            [
                {
                    "active": true,
                    "fullName": "Unknown Team Player",
                    "defaultPositionId": 9,
                    "eligibleSlots": [10, 5, 12, 16, 17],
                    "proTeamId": 999,
                    "id": 99990
                }
            ]
            """;

        var players = _scraper.ParseJson(json);

        // Player with unknown proTeamId is skipped
        players.Should().BeEmpty();
    }

    [Fact]
    public void HandlesUnknownPositionId()
    {
        var json = """
            [
                {
                    "active": true,
                    "fullName": "Unknown Position Player",
                    "defaultPositionId": 999,
                    "eligibleSlots": [10, 16, 17],
                    "proTeamId": 10,
                    "id": 99991
                }
            ]
            """;

        var players = _scraper.ParseJson(json);

        // Player is still included; only positions from known eligible slots are populated
        players.Should().HaveCount(1);
        players[0].Name.Should().Be("Unknown Position Player");
        players[0].Positions.Should().Contain("RF"); // slot 10 → RF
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
