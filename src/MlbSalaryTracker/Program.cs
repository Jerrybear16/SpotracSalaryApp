using Microsoft.Extensions.Configuration;
using MlbSalaryTracker.Models;
using MlbSalaryTracker.Services;
using Serilog;

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(configuration)
    .CreateLogger();

try
{
    var (outputFormat, outputPath) = ParseCliArgs(args, configuration);

    Log.Information("MLB Salary Tracker starting");
    Log.Information("League minimum salary: {LeagueMin}", configuration.GetValue<int>("LeagueMinimumSalary"));
    Log.Information("Output format: {Format}, Output path: {Path}", outputFormat, outputPath);

    // 1. Scrape Spotrac salary data
    var spotracScraper = new SpotracScraper(Log.Logger);
    var spotracPlayers = await spotracScraper.ScrapePlayersAsync();
    Log.Information("Spotrac: {Count} players scraped", spotracPlayers.Count);

    // 2. Scrape ESPN fantasy player pool
    var espnScraper = new EspnScraper(Log.Logger);
    var espnPlayers = await espnScraper.ScrapePlayersAsync();
    Log.Information("ESPN: {Count} active players scraped", espnPlayers.Count);

    // 3. Match players
    var leagueMinimum = configuration.GetValue<int>("LeagueMinimumSalary");
    var matcher = new PlayerMatcher(Log.Logger, leagueMinimum);
    var results = matcher.Match(espnPlayers, spotracPlayers);

    // 4. Export results
    ExportResults(results, outputFormat, outputPath);

    // 5. Log summary stats
    LogSummary(results);

    Log.Information("MLB Salary Tracker completed successfully");
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
    Environment.ExitCode = 1;
}
finally
{
    Log.CloseAndFlush();
}

static (string Format, string Path) ParseCliArgs(string[] args, IConfiguration config)
{
    var format = "csv";
    var path = config["OutputFilePath"] ?? "output/players.csv";

    for (var i = 0; i < args.Length; i++)
    {
        switch (args[i])
        {
            case "--output-format" when i + 1 < args.Length:
                format = args[++i].ToLowerInvariant();
                if (format is not ("csv" or "xlsx" or "both"))
                {
                    Log.Warning("Unknown output format '{Format}', defaulting to csv", format);
                    format = "csv";
                }
                break;

            case "--output-path" when i + 1 < args.Length:
                path = args[++i];
                break;
        }
    }

    return (format, PathResolver.ResolveFromSolutionRoot(path));
}

static void ExportResults(List<PlayerRecord> results, string format, string path)
{
    var basePath = Path.ChangeExtension(path, null);

    if (format is "csv" or "both")
    {
        var csvPath = basePath + ".csv";
        var csvExporter = new CsvExporter();
        csvExporter.Export(results, csvPath);
        Log.Information("CSV exported to {Path}", csvPath);
    }

    if (format is "xlsx" or "both")
    {
        var xlsxPath = basePath + ".xlsx";
        var xlsxExporter = new XlsxExporter();
        xlsxExporter.Export(results, xlsxPath);
        Log.Information("XLSX exported to {Path}", xlsxPath);
    }
}

static void LogSummary(List<PlayerRecord> results)
{
    var total = results.Count;
    var bySource = results
        .GroupBy(r => r.SalarySource)
        .ToDictionary(g => g.Key, g => g.Count());

    var matched = bySource.GetValueOrDefault(SalarySource.Spotrac);
    var freeAgent = bySource.GetValueOrDefault(SalarySource.LeagueMinimum_FreeAgent);
    var arbitration = bySource.GetValueOrDefault(SalarySource.LeagueMinimum_Arbitration);
    var teamControl = bySource.GetValueOrDefault(SalarySource.LeagueMinimum_TeamControl);
    var notFound = bySource.GetValueOrDefault(SalarySource.LeagueMinimum_NotFound);

    Log.Information("=== Summary ===");
    Log.Information("Total ESPN players: {Total}", total);
    Log.Information("Matched (Spotrac salary): {Count}", matched);
    Log.Information("League minimum — Free Agent: {Count}", freeAgent);
    Log.Information("League minimum — Arbitration: {Count}", arbitration);
    Log.Information("League minimum — Team Control: {Count}", teamControl);
    Log.Information("League minimum — Not Found: {Count}", notFound);
}
