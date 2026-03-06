namespace MlbSalaryTracker.Models;

public record SpotracPlayer
{
    public required string Name { get; init; }
    public required string Team { get; init; }
    public required string Position { get; init; }
    public int Salary { get; init; }
    public SalarySource SalarySource { get; init; }
    public string? ContractStatus { get; init; }
    public int? ContractYearsRemaining { get; init; }
    public long? ContractTotalValue { get; init; }
}
