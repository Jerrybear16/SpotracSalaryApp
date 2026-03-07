using FluentAssertions;
using MlbSalaryTracker.Models;
using MlbSalaryTracker.Services;

namespace MlbSalaryTrackerTests.Unit;

public class CsvExporterTests : IDisposable
{
    private readonly CsvExporter _exporter;
    private readonly string _tempFile;

    public CsvExporterTests()
    {
        _exporter = new CsvExporter();
        _tempFile = Path.Combine(Path.GetTempPath(), $"csv-test-{Guid.NewGuid()}.csv");
    }

    public void Dispose()
    {
        if (File.Exists(_tempFile))
            File.Delete(_tempFile);
    }

    [Fact]
    public void WritesHeaderRow()
    {
        var players = new List<PlayerRecord>
        {
            new()
            {
                Name = "Test Player", Team = "NYY",
                Positions = new List<string> { "RF" },
                Salary = 1000000, SalarySource = SalarySource.Spotrac, EspnId = 1
            }
        };

        _exporter.Export(players, _tempFile);

        var lines = File.ReadAllLines(_tempFile);
        lines.Should().NotBeEmpty();
        lines[0].Should().Be("Name,Team,Position,Salary,ContractStatus,ContractYearsRemaining,ContractTotalValue,SalarySource");
    }

    [Fact]
    public void WritesPlayerData()
    {
        var players = new List<PlayerRecord>
        {
            new()
            {
                Name = "Aaron Judge", Team = "NYY",
                Positions = new List<string> { "RF", "DH" },
                Salary = 40000000, SalarySource = SalarySource.Spotrac, EspnId = 33192,
                ContractStatus = "Active", ContractYearsRemaining = 7,
                ContractTotalValue = 360000000
            }
        };

        _exporter.Export(players, _tempFile);

        var lines = File.ReadAllLines(_tempFile);
        lines.Length.Should().BeGreaterThanOrEqualTo(2);
        lines[1].Should().Be("Aaron Judge,NYY,RF/DH,40000000,Active,7,360000000,Spotrac");
    }

    [Fact]
    public void HandlesSpecialCharactersInName()
    {
        var players = new List<PlayerRecord>
        {
            new()
            {
                Name = "Soto, Jr.", Team = "NYM",
                Positions = new List<string> { "RF" },
                Salary = 500000, SalarySource = SalarySource.LeagueMinimum_NotFound, EspnId = 2
            },
            new()
            {
                Name = "José Ramírez", Team = "CLE",
                Positions = new List<string> { "3B" },
                Salary = 26000000, SalarySource = SalarySource.Spotrac, EspnId = 3
            }
        };

        _exporter.Export(players, _tempFile);

        var lines = File.ReadAllLines(_tempFile);
        lines.Length.Should().BeGreaterThanOrEqualTo(3);

        // CsvHelper should quote the name containing a comma
        lines[1].Should().Contain("\"Soto, Jr.\"");

        // Accented characters should pass through unchanged
        lines[2].Should().Contain("José Ramírez");
    }

    [Fact]
    public void WritesAllRecords()
    {
        var players = new List<PlayerRecord>
        {
            new() { Name = "Player One", Team = "NYY", Positions = new List<string> { "SP" }, Salary = 100, SalarySource = SalarySource.Spotrac, EspnId = 1 },
            new() { Name = "Player Two", Team = "BOS", Positions = new List<string> { "C" }, Salary = 200, SalarySource = SalarySource.Spotrac, EspnId = 2 },
            new() { Name = "Player Three", Team = "LAD", Positions = new List<string> { "SS" }, Salary = 300, SalarySource = SalarySource.Spotrac, EspnId = 3 }
        };

        _exporter.Export(players, _tempFile);

        var lines = File.ReadAllLines(_tempFile);
        lines.Should().HaveCount(4); // 1 header + 3 data rows
    }
}
