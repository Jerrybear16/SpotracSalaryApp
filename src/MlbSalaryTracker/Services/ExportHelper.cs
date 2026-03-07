namespace MlbSalaryTracker.Services;

internal static class ExportHelper
{
    internal static string FormatPositions(List<string> positions) =>
        string.Join("/", positions);

    internal static void EnsureDirectoryExists(string outputPath)
    {
        var directory = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);
    }
}
