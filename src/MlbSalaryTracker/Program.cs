using Microsoft.Extensions.Configuration;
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
    Log.Information("MLB Salary Tracker starting");
    Log.Information("League minimum salary: {LeagueMin}", configuration.GetValue<int>("LeagueMinimumSalary"));
    Log.Information("Request delay: {DelayMs}ms", configuration.GetValue<int>("RequestDelayMs"));
    Log.Information("Output path: {OutputPath}", configuration["OutputFilePath"]);
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
