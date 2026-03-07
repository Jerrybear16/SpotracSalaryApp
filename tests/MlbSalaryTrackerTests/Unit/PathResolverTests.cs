using FluentAssertions;
using MlbSalaryTracker.Services;

namespace MlbSalaryTrackerTests.Unit;

public class PathResolverTests
{
    [Fact]
    public void AbsolutePathIsReturnedUnchanged()
    {
        var absolutePath = @"C:\some\absolute\path\output.csv";

        var result = PathResolver.ResolveFromSolutionRoot(absolutePath);

        result.Should().Be(absolutePath);
    }

    [Fact]
    public void RelativePathResolvesToSolutionRoot()
    {
        var result = PathResolver.ResolveFromSolutionRoot("output/players.csv");

        var directory = Path.GetDirectoryName(result)!;
        // The resolved directory's parent should be the solution root (contains .sln)
        var solutionRoot = Path.GetDirectoryName(directory)!;
        File.Exists(Path.Combine(solutionRoot, "MlbSalaryTracker.sln")).Should().BeTrue();
    }

    [Fact]
    public void ResolvedPathIsAbsolute()
    {
        var result = PathResolver.ResolveFromSolutionRoot("output/players.csv");

        Path.IsPathRooted(result).Should().BeTrue();
    }
}
