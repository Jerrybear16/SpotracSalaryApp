namespace MlbSalaryTracker.Services;

public static class PathResolver
{
    /// <summary>
    /// Resolves a path against the solution root when it is relative.
    /// Absolute paths are returned unchanged.
    /// Falls back to AppContext.BaseDirectory if the solution root cannot be found
    /// (e.g. when running as a published standalone executable).
    /// </summary>
    public static string ResolveFromSolutionRoot(string path)
    {
        if (Path.IsPathRooted(path)) return path;
        var root = FindSolutionRoot() ?? AppContext.BaseDirectory;
        return Path.GetFullPath(Path.Combine(root, path));
    }

    private static string? FindSolutionRoot()
    {
        var dir = AppContext.BaseDirectory;
        while (dir != null)
        {
            if (Directory.GetFiles(dir, "*.sln").Length > 0)
                return dir;
            dir = Directory.GetParent(dir)?.FullName;
        }
        return null;
    }
}
