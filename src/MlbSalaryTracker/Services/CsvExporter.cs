using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using MlbSalaryTracker.Models;

namespace MlbSalaryTracker.Services;

public class CsvExporter : ICsvExporter
{
    public void Export(List<PlayerRecord> players, string outputPath)
    {
        var directory = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        using var writer = new StreamWriter(outputPath);
        using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);

        csv.Context.RegisterClassMap<CsvRowMap>();
        csv.WriteRecords(players.Select(ToRow));
    }

    private static CsvRow ToRow(PlayerRecord player)
    {
        return new CsvRow
        {
            Name = player.Name,
            Team = player.Team,
            Position = string.Join("/", player.Positions),
            Salary = player.Salary,
            ContractStatus = player.ContractStatus ?? "",
            ContractYearsRemaining = player.ContractYearsRemaining,
            ContractTotalValue = player.ContractTotalValue,
            SalarySource = player.SalarySource.ToString()
        };
    }

    private sealed class CsvRow
    {
        public string Name { get; set; } = "";
        public string Team { get; set; } = "";
        public string Position { get; set; } = "";
        public int Salary { get; set; }
        public string ContractStatus { get; set; } = "";
        public int? ContractYearsRemaining { get; set; }
        public long? ContractTotalValue { get; set; }
        public string SalarySource { get; set; } = "";
    }

    private sealed class CsvRowMap : ClassMap<CsvRow>
    {
        public CsvRowMap()
        {
            Map(m => m.Name).Index(0);
            Map(m => m.Team).Index(1);
            Map(m => m.Position).Index(2);
            Map(m => m.Salary).Index(3);
            Map(m => m.ContractStatus).Index(4);
            Map(m => m.ContractYearsRemaining).Index(5);
            Map(m => m.ContractTotalValue).Index(6);
            Map(m => m.SalarySource).Index(7);
        }
    }
}
