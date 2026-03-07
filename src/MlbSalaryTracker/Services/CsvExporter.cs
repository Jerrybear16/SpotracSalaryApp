using System.Globalization;
using CsvHelper;
using MlbSalaryTracker.Models;

namespace MlbSalaryTracker.Services;

public class CsvExporter : ICsvExporter
{
    public void Export(List<PlayerRecord> players, string outputPath)
    {
        ExportHelper.EnsureDirectoryExists(outputPath);

        using var writer = new StreamWriter(outputPath);
        using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);

        csv.WriteRecords(players.Select(ToRow));
    }

    private static CsvRow ToRow(PlayerRecord player)
    {
        return new CsvRow
        {
            Name = player.Name,
            Team = player.Team,
            Position = ExportHelper.FormatPositions(player.Positions),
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
}
