using ClosedXML.Excel;
using MlbSalaryTracker.Models;

namespace MlbSalaryTracker.Services;

public class XlsxExporter : IXlsxExporter
{
    private static readonly string[] Headers =
    {
        "Name", "Team", "Position", "Salary",
        "ContractStatus", "ContractYearsRemaining", "ContractTotalValue", "SalarySource"
    };

    public void Export(List<PlayerRecord> players, string outputPath)
    {
        var directory = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Players");

        WriteHeaders(worksheet);
        WriteRows(worksheet, players);
        worksheet.Columns().AdjustToContents();

        workbook.SaveAs(outputPath);
    }

    private static void WriteHeaders(IXLWorksheet worksheet)
    {
        for (var i = 0; i < Headers.Length; i++)
        {
            var cell = worksheet.Cell(1, i + 1);
            cell.Value = Headers[i];
            cell.Style.Font.Bold = true;
        }
    }

    private static void WriteRows(IXLWorksheet worksheet, List<PlayerRecord> players)
    {
        for (var row = 0; row < players.Count; row++)
        {
            var player = players[row];
            var xlRow = row + 2; // 1-based, skip header

            worksheet.Cell(xlRow, 1).Value = player.Name;
            worksheet.Cell(xlRow, 2).Value = player.Team;
            worksheet.Cell(xlRow, 3).Value = string.Join("/", player.Positions);
            worksheet.Cell(xlRow, 4).Value = player.Salary;
            worksheet.Cell(xlRow, 5).Value = player.ContractStatus ?? "";
            worksheet.Cell(xlRow, 6).Value = player.ContractYearsRemaining ?? 0;
            worksheet.Cell(xlRow, 7).Value = player.ContractTotalValue ?? 0;
            worksheet.Cell(xlRow, 8).Value = player.SalarySource.ToString();
        }
    }
}
