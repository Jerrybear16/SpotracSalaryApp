using MlbSalaryTracker.Models;

namespace MlbSalaryTracker.Services;

public interface IXlsxExporter
{
    void Export(List<PlayerRecord> players, string outputPath);
}
