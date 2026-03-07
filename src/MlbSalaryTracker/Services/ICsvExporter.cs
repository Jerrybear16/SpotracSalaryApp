using MlbSalaryTracker.Models;

namespace MlbSalaryTracker.Services;

public interface ICsvExporter
{
    void Export(List<PlayerRecord> players, string outputPath);
}
