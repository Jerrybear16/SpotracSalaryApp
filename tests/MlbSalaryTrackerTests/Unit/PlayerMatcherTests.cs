using FluentAssertions;
using MlbSalaryTracker.Models;
using MlbSalaryTracker.Services;
using Serilog;

namespace MlbSalaryTrackerTests.Unit;

public class PlayerMatcherTests
{
    private readonly PlayerMatcher _matcher;
    private const int LeagueMinimum = 780000;

    public PlayerMatcherTests()
    {
        var logger = new LoggerConfiguration().CreateLogger();
        _matcher = new PlayerMatcher(logger, LeagueMinimum);
    }

    [Fact]
    public void ExactMatch_ReturnsSalaryFromSpotrac()
    {
        var espn = new List<EspnPlayer>
        {
            new()
            {
                Name = "Aaron Judge", Team = "NYY",
                Positions = new List<string> { "RF", "DH" },
                EspnId = 33192, IsActive = true
            }
        };
        var spotrac = new List<SpotracPlayer>
        {
            new()
            {
                Name = "Aaron Judge", Team = "NYY",
                Position = "RF", Salary = 40000000,
                SalarySource = SalarySource.Spotrac
            }
        };

        var results = _matcher.Match(espn, spotrac);

        results.Should().HaveCount(1);
        var player = results[0];
        player.Name.Should().Be("Aaron Judge");
        player.Team.Should().Be("NYY");
        player.Positions.Should().BeEquivalentTo(new[] { "RF", "DH" });
        player.Salary.Should().Be(40000000);
        player.SalarySource.Should().Be(SalarySource.Spotrac);
        player.EspnId.Should().Be(33192);
    }

    [Fact]
    public void MatchWithNoSalary_FreeAgent()
    {
        var espn = new List<EspnPlayer>
        {
            new()
            {
                Name = "Free Agent Guy", Team = "NYM",
                Positions = new List<string> { "1B" },
                EspnId = 10001, IsActive = true
            }
        };
        var spotrac = new List<SpotracPlayer>
        {
            new()
            {
                Name = "Free Agent Guy", Team = "NYM",
                Position = "1B", Salary = 0,
                SalarySource = SalarySource.Spotrac,
                ContractStatus = "UFA"
            }
        };

        var results = _matcher.Match(espn, spotrac);

        results.Should().HaveCount(1);
        results[0].Salary.Should().Be(LeagueMinimum);
        results[0].SalarySource.Should().Be(SalarySource.LeagueMinimum_FreeAgent);
    }

    [Fact]
    public void MatchWithNoSalary_Arbitration()
    {
        var espn = new List<EspnPlayer>
        {
            new()
            {
                Name = "Arb Eligible Guy", Team = "LAD",
                Positions = new List<string> { "SS" },
                EspnId = 10002, IsActive = true
            }
        };
        var spotrac = new List<SpotracPlayer>
        {
            new()
            {
                Name = "Arb Eligible Guy", Team = "LAD",
                Position = "SS", Salary = 0,
                SalarySource = SalarySource.Spotrac,
                ContractStatus = "Arb 1"
            }
        };

        var results = _matcher.Match(espn, spotrac);

        results.Should().HaveCount(1);
        results[0].Salary.Should().Be(LeagueMinimum);
        results[0].SalarySource.Should().Be(SalarySource.LeagueMinimum_Arbitration);
    }

    [Fact]
    public void MatchWithNoSalary_TeamControl()
    {
        var espn = new List<EspnPlayer>
        {
            new()
            {
                Name = "Rookie Guy", Team = "BAL",
                Positions = new List<string> { "CF" },
                EspnId = 10003, IsActive = true
            }
        };
        var spotrac = new List<SpotracPlayer>
        {
            new()
            {
                Name = "Rookie Guy", Team = "BAL",
                Position = "CF", Salary = 0,
                SalarySource = SalarySource.Spotrac,
                ContractStatus = "Pre-Arb"
            }
        };

        var results = _matcher.Match(espn, spotrac);

        results.Should().HaveCount(1);
        results[0].Salary.Should().Be(LeagueMinimum);
        results[0].SalarySource.Should().Be(SalarySource.LeagueMinimum_TeamControl);
    }

    [Fact]
    public void NoMatch_NotFound()
    {
        var espn = new List<EspnPlayer>
        {
            new()
            {
                Name = "Unknown Player", Team = "TEX",
                Positions = new List<string> { "SP" },
                EspnId = 10004, IsActive = true
            }
        };
        var spotrac = new List<SpotracPlayer>(); // empty — no Spotrac data

        var results = _matcher.Match(espn, spotrac);

        results.Should().HaveCount(1);
        results[0].Name.Should().Be("Unknown Player");
        results[0].Salary.Should().Be(LeagueMinimum);
        results[0].SalarySource.Should().Be(SalarySource.LeagueMinimum_NotFound);
    }

    [Fact]
    public void TeamMismatch_DoesNotMatch()
    {
        var espn = new List<EspnPlayer>
        {
            new()
            {
                Name = "Traded Player", Team = "NYM",
                Positions = new List<string> { "3B" },
                EspnId = 10005, IsActive = true
            }
        };
        var spotrac = new List<SpotracPlayer>
        {
            new()
            {
                Name = "Traded Player", Team = "ATL",
                Position = "3B", Salary = 15000000,
                SalarySource = SalarySource.Spotrac
            }
        };

        var results = _matcher.Match(espn, spotrac);

        results.Should().HaveCount(1);
        results[0].SalarySource.Should().Be(SalarySource.LeagueMinimum_NotFound);
        results[0].Salary.Should().Be(LeagueMinimum);
    }

    [Fact]
    public void PositionMismatch_DoesNotMatch()
    {
        var espn = new List<EspnPlayer>
        {
            new()
            {
                Name = "Position Switch", Team = "BOS",
                Positions = new List<string> { "SP" },
                EspnId = 10006, IsActive = true
            }
        };
        var spotrac = new List<SpotracPlayer>
        {
            new()
            {
                Name = "Position Switch", Team = "BOS",
                Position = "RP", Salary = 5000000,
                SalarySource = SalarySource.Spotrac
            }
        };

        var results = _matcher.Match(espn, spotrac);

        results.Should().HaveCount(1);
        results[0].SalarySource.Should().Be(SalarySource.LeagueMinimum_NotFound);
        results[0].Salary.Should().Be(LeagueMinimum);
    }

    [Fact]
    public void MultiplePositions_MatchesOnOverlap()
    {
        var espn = new List<EspnPlayer>
        {
            new()
            {
                Name = "Utility Guy", Team = "HOU",
                Positions = new List<string> { "2B", "SS" },
                EspnId = 10007, IsActive = true
            }
        };
        var spotrac = new List<SpotracPlayer>
        {
            new()
            {
                Name = "Utility Guy", Team = "HOU",
                Position = "SS", Salary = 8000000,
                SalarySource = SalarySource.Spotrac
            }
        };

        var results = _matcher.Match(espn, spotrac);

        results.Should().HaveCount(1);
        results[0].Salary.Should().Be(8000000);
        results[0].SalarySource.Should().Be(SalarySource.Spotrac);
    }
}
