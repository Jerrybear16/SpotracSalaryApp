using MlbSalaryTracker.Models;

namespace MlbSalaryTracker.Services;

public interface ICsvExporter
{
    void Export(List<Player> players, string outputPath);
}
